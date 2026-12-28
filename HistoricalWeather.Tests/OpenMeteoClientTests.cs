using System.Net;
using HistoricalWeather.Api;
using Microsoft.Extensions.Options;

namespace HistoricalWeather.Tests;

public sealed class OpenMeteoClientTests
{
    [Fact]
    public async Task GetWeatherRequestsTheLocationLocalDay()
    {
        string? requestUri = null;
        using var httpClient = new HttpClient(new RecordingHandler(request =>
        {
            requestUri = request.RequestUri?.ToString();
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """{"daily":{"time":["2021-02-27"],"temperature_2m_min":[9.8],"temperature_2m_max":[22.8],"precipitation_sum":[30.2]}}""")
            };
        }));
        var client = new OpenMeteoClient(
            httpClient,
            Options.Create(new OpenMeteoOptions()));

        var weather = await client.GetDailyWeatherAsync(new DateOnly(2021, 2, 27));

        Assert.NotNull(weather);
        Assert.Contains("timezone=auto", requestUri);
        Assert.Contains("start_date=2021-02-27", requestUri);
        Assert.Contains("end_date=2021-02-27", requestUri);
        Assert.Equal(new DateOnly(2021, 2, 27), weather.Date);
    }

    private sealed class RecordingHandler(Func<HttpRequestMessage, HttpResponseMessage> respond)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
            => Task.FromResult(respond(request));
    }
}
