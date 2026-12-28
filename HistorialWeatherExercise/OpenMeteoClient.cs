using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;

namespace HistoricalWeather.Api;

public sealed class OpenMeteoOptions
{
    public const string SectionName = "OpenMeteo";

    public string BaseUrl { get; set; } = "https://archive-api.open-meteo.com/v1/archive";
    public double Latitude { get; set; } = 32.78;
    public double Longitude { get; set; } = -96.8;
}

public sealed class DailyWeather
{
    [JsonPropertyName("date")]
    public DateOnly Date { get; init; }

    [JsonPropertyName("minTemp")]
    public double? MinTemperature { get; init; }

    [JsonPropertyName("maxTemp")]
    public double? MaxTemperature { get; init; }

    [JsonPropertyName("precipitation")]
    public double? PrecipitationSum { get; init; }
}

public class OpenMeteoClient
{
    private readonly HttpClient _httpClient;
    private readonly OpenMeteoOptions _options;

    public OpenMeteoClient(HttpClient httpClient, IOptions<OpenMeteoOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;

        if (_httpClient.BaseAddress is null)
        {
            _httpClient.BaseAddress = new Uri(_options.BaseUrl);
        }

        _httpClient.Timeout = TimeSpan.FromSeconds(10);
    }

    public virtual Task<DailyWeather?> GetDailyWeatherAsync(
        DateOnly date,
        CancellationToken cancellationToken = default)
        => GetWeatherAsync(date, cancellationToken);

    public virtual async Task<DailyWeather?> GetWeatherAsync(
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        var dateText = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var latitude = _options.Latitude.ToString(CultureInfo.InvariantCulture);
        var longitude = _options.Longitude.ToString(CultureInfo.InvariantCulture);

        var requestUri = $"?latitude={latitude}&longitude={longitude}" +
            $"&start_date={dateText}&end_date={dateText}" +
            "&daily=temperature_2m_min,temperature_2m_max,precipitation_sum&timezone=auto";

        using var response = await _httpClient.GetAsync(requestUri, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        OpenMeteoResponse? payload;
        try
        {
            payload = await response.Content.ReadFromJsonAsync<OpenMeteoResponse>(
                cancellationToken: cancellationToken);
        }
        catch (System.Text.Json.JsonException)
        {
            return null;
        }

        var daily = payload?.Daily;
        if (daily is null ||
            daily.Time is null || daily.Time.Count == 0 ||
            daily.Temperature2mMin is null ||
            daily.Temperature2mMax is null ||
            daily.PrecipitationSum is null)
        {
            return null;
        }

        if (!DateOnly.TryParseExact(
                daily.Time[0],
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var responseDate))
        {
            return null;
        }

        if (daily.Temperature2mMin.Count == 0 ||
            daily.Temperature2mMax.Count == 0 ||
            daily.PrecipitationSum.Count == 0 ||
            daily.Temperature2mMin[0] is null ||
            daily.Temperature2mMax[0] is null ||
            daily.PrecipitationSum[0] is null)
        {
            return null;
        }

        return new DailyWeather
        {
            Date = responseDate,
            MinTemperature = daily.Temperature2mMin[0],
            MaxTemperature = daily.Temperature2mMax[0],
            PrecipitationSum = daily.PrecipitationSum[0]
        };
    }

    private sealed class OpenMeteoResponse
    {
        [JsonPropertyName("daily")]
        public OpenMeteoDaily? Daily { get; init; }
    }

    private sealed class OpenMeteoDaily
    {
        [JsonPropertyName("time")]
        public IReadOnlyList<string>? Time { get; init; }

        [JsonPropertyName("temperature_2m_min")]
        public IReadOnlyList<double?>? Temperature2mMin { get; init; }

        [JsonPropertyName("temperature_2m_max")]
        public IReadOnlyList<double?>? Temperature2mMax { get; init; }

        [JsonPropertyName("precipitation_sum")]
        public IReadOnlyList<double?>? PrecipitationSum { get; init; }
    }
}
