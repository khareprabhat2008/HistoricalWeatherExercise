# Historical Weather

A .NET API and Angular UI that read dates from `dates.txt`, fetch historical weather for Dallas from the [Open-Meteo Historical Weather API](https://open-meteo.com/en/docs/historical-weather-api), store successful results locally, and display them in a page.

## Projects

| Project | Purpose |
|---|---|
| `HistorialWeatherExercise/HistoricalWeather.Api.csproj` | ASP.NET Core API targeting .NET 10 |
| `HistoricalWeather-UI/` | Angular 22 UI |
| `HistoricalWeather.Tests/` | xUnit tests |

## Prerequisites

- .NET 10 SDK
- Node.js `^22.22.3`, `^24.15.0`, or `>=26.0.0`
- npm 10.9.2 (the version declared in `HistoricalWeather-UI/package.json`)
- Network access to the Open-Meteo archive API for dates not present in the local cache

The API does not require an API key.

## Run the backend

From the repository root, start the HTTP launch profile:

```powershell
dotnet run --project .\HistorialWeatherExercise\HistoricalWeather.Api.csproj --launch-profile http
```

The API listens at `http://localhost:5191`. The weather endpoint is `http://localhost:5191/api/weather`.

## Run the UI

In a separate terminal, install dependencies and start the Angular development server:

```powershell
Set-Location .\HistoricalWeather-UI
npm install
npm start
```

Open `http://127.0.0.1:55993`. Keep the backend running: the Angular development proxy forwards `/api` requests to `http://localhost:5191`.

## Assumptions

- The API reads dates from `HistorialWeatherExercise/dates.txt` relative to the API content root. The supplied file has three valid date formats and one invalid date.
- Valid dates are requested individually from Open-Meteo. The configured location is Dallas, Texas (latitude 32.78, longitude -96.8); `timezone=auto` uses the location's local day boundaries.
- Successful daily results are stored as `weather-data/yyyy-MM-dd.json` under the API content root and are reused on later requests. Remove old cache files after changing date/timezone semantics so they can be fetched and saved again.
- The API base URL and coordinates are configured in `HistorialWeatherExercise/appsettings.json`; the development proxy uses the HTTP backend port from the `http` launch profile.

## Tests

Run the backend tests from the repository root:

```powershell
dotnet test .\HistoricalWeather.Tests\HistoricalWeather.Tests.csproj
```

Run the UI build and tests from `HistoricalWeather-UI/`:

```powershell
npm run build
npm test
```
