namespace HistoricalWeather.Api;

public sealed record WeatherResult(
    DateOnly Date,
    double? MinTemp,
    double? MaxTemp,
    double? Precipitation,
    string Status,
    string? Error);

public sealed record WeatherResponse(
    IReadOnlyList<WeatherResult> Results,
    IReadOnlyList<InvalidDate> Errors);

public sealed record WeatherServiceResult(
    IReadOnlyList<WeatherResult> Results,
    IReadOnlyList<InvalidDate> Errors);

public class WeatherService
{
    private readonly WeatherStore _store;
    private readonly OpenMeteoClient _openMeteoClient;
    private readonly string _datesFilePath;

    public WeatherService(
        WeatherStore store,
        OpenMeteoClient openMeteoClient,
        string datesFilePath = "dates.txt")
    {
        _store = store;
        _openMeteoClient = openMeteoClient;
        _datesFilePath = datesFilePath;
    }

    public Task<WeatherResponse> GetWeatherAsync(
        CancellationToken cancellationToken = default)
        => GetAsync(cancellationToken);

    public async Task<WeatherResponse> GetAsync(
        CancellationToken cancellationToken = default)
    {
        string[] lines;
        try
        {
            lines = await File.ReadAllLinesAsync(_datesFilePath, cancellationToken);
        }
        catch (IOException)
        {
            lines = [];
        }

        var parsed = DateParser.Parse(lines);
        var results = new List<WeatherResult>();

        foreach (var date in parsed.ValidDates)
        {
            cancellationToken.ThrowIfCancellationRequested();

            DailyWeather? weather;
            try
            {
                weather = await _store.ReadAsync(date, cancellationToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                weather = null;
            }

            if (weather is null)
            {
                try
                {
                    weather = await _openMeteoClient.GetDailyWeatherAsync(date, cancellationToken);
                }
                catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
                {
                    weather = null;
                }
                catch (Exception exception) when (exception is not OperationCanceledException)
                {
                    weather = null;
                }

                if (weather is not null)
                {
                    try
                    {
                        await _store.SaveAsync(weather, cancellationToken);
                    }
                    catch (Exception exception) when (exception is not OperationCanceledException)
                    {
                        // The fetched result is still usable when caching fails.
                    }
                }
            }

            if (weather is null)
            {
                results.Add(new WeatherResult(
                    date,
                    null,
                    null,
                    null,
                    "error",
                    "Unable to retrieve weather data"));
            }
            else
            {
                results.Add(new WeatherResult(
                    weather.Date,
                    weather.MinTemperature,
                    weather.MaxTemperature,
                    weather.PrecipitationSum,
                    "ok",
                    null));
            }
        }

        return new WeatherResponse(results, parsed.Errors);
    }

    public async Task<WeatherServiceResult> ProcessAsync(
        CancellationToken cancellationToken = default)
    {
        var response = await GetAsync(cancellationToken);
        return new WeatherServiceResult(response.Results, response.Errors);
    }
}
