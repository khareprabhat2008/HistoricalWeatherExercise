using HistoricalWeather.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("WeatherUi", policy =>
        policy.WithOrigins("http://127.0.0.1:55993")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

builder.Services.Configure<OpenMeteoOptions>(
    builder.Configuration.GetSection(OpenMeteoOptions.SectionName));

builder.Services.AddHttpClient<OpenMeteoClient>((serviceProvider, httpClient) =>
{
    var options = builder.Configuration
        .GetSection(OpenMeteoOptions.SectionName)
        .Get<OpenMeteoOptions>() ?? new OpenMeteoOptions();

    httpClient.BaseAddress = new Uri(options.BaseUrl);
    httpClient.Timeout = TimeSpan.FromSeconds(10);
});

builder.Services.AddSingleton(serviceProvider =>
    new WeatherStore(Path.Combine(builder.Environment.ContentRootPath, "weather-data")));

builder.Services.AddSingleton(serviceProvider =>
    new WeatherService(
        serviceProvider.GetRequiredService<WeatherStore>(),
        serviceProvider.GetRequiredService<OpenMeteoClient>(),
        Path.Combine(builder.Environment.ContentRootPath, "dates.txt")));

var app = builder.Build();

app.UseCors("WeatherUi");

app.MapGet("/", () => "Hello World!");

app.MapGet("/api/weather", async (
    WeatherService weatherService,
    CancellationToken cancellationToken) =>
    await weatherService.GetAsync(cancellationToken));

app.Run();
