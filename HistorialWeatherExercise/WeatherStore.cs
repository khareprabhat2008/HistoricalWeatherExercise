using System.Text.Json;

namespace HistoricalWeather.Api;

public class WeatherStore
{
    private readonly string _directory;

    public WeatherStore(string directory = "weather-data")
    {
        _directory = directory;
    }

    public virtual async Task<DailyWeather?> ReadAsync(
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        var path = GetFilePath(date);

        if (!File.Exists(path))
        {
            return null;
        }

        try
        {
            await using var stream = File.OpenRead(path);
            var weather = await JsonSerializer.DeserializeAsync<DailyWeather>(
                stream,
                cancellationToken: cancellationToken);

            return weather?.Date == date ? weather : null;
        }
        catch (IOException)
        {
            return null;
        }
        catch (JsonException)
        {
            return null;
        }
        catch (NotSupportedException)
        {
            return null;
        }
    }

    public virtual async Task SaveAsync(
        DailyWeather weather,
        CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(_directory);
        var path = GetFilePath(weather.Date);
        var temporaryPath = path + ".tmp";

        await using (var stream = File.Create(temporaryPath))
        {
            await JsonSerializer.SerializeAsync(stream, weather, cancellationToken: cancellationToken);
        }

        File.Move(temporaryPath, path, overwrite: true);
    }

    private string GetFilePath(DateOnly date)
        => Path.Combine(_directory, date.ToString("yyyy-MM-dd") + ".json");
}
