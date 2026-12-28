using HistoricalWeather.Api;

namespace HistoricalWeather.Tests;

public sealed class WeatherServiceTests
{
    [Fact]
    public async Task GetAsyncReturnsErrorWhenDatesFileIsMissing()
    {
        var directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);

        try
        {
            var service = new WeatherService(
                new WeatherStore(Path.Combine(directory, "weather-data")),
                new TimeoutOnceOpenMeteoClient(),
                Path.Combine(directory, "dates.txt"));

            var response = await service.GetAsync();

            Assert.Empty(response.Results);
            var error = Assert.Single(response.Errors);
            Assert.Equal("dates.txt", error.Input);
            Assert.Equal("Unable to read dates file", error.Message);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task GetAsyncContinuesAfterOpenMeteoTimeoutForOneDate()
    {
        var directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);

        try
        {
            var datesFile = Path.Combine(directory, "dates.txt");
            await File.WriteAllLinesAsync(datesFile, ["02/27/2021", "June 2, 2022"]);

            var service = new WeatherService(
                new WeatherStore(Path.Combine(directory, "weather-data")),
                new TimeoutOnceOpenMeteoClient(),
                datesFile);

            var response = await service.GetAsync();

            Assert.Equal(2, response.Results.Count);
            Assert.Equal("error", response.Results[0].Status);
            Assert.Equal("ok", response.Results[1].Status);
            Assert.Equal(new DateOnly(2022, 6, 2), response.Results[1].Date);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    private sealed class TimeoutOnceOpenMeteoClient : OpenMeteoClient
    {
        public TimeoutOnceOpenMeteoClient()
            : base(new HttpClient(), Microsoft.Extensions.Options.Options.Create(new OpenMeteoOptions()))
        {
        }

        public override Task<DailyWeather?> GetDailyWeatherAsync(
            DateOnly date,
            CancellationToken cancellationToken = default)
        {
            if (date == new DateOnly(2021, 2, 27))
            {
                return Task.FromException<DailyWeather?>(new TaskCanceledException("Request timed out"));
            }

            return Task.FromResult<DailyWeather?>(new DailyWeather
            {
                Date = date,
                MinTemperature = 12,
                MaxTemperature = 22,
                PrecipitationSum = 0
            });
        }
    }
}
