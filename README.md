# Weather Exercise

A small app that reads dates from a file, fetches historical weather for Dallas, TX from the [Open-Meteo Historical Weather API](https://open-meteo.com/en/docs/historical-weather-api), and shows the results in a web page.

**Status:** in progress. The projects are set up; features are being added in small commits.

## Projects

| Project | Purpose |
|---|---|
| `Weather.Api` | ASP.NET Core backend (.NET 10) |
| `weather-ui` | Angular 20 frontend |
| `Weather.Tests` | xUnit tests |

## Prerequisites

- Visual Studio 2026 with the **ASP.NET and web development** and **Node.js development** workloads
- .NET 10 SDK
- Node.js 20.19+, 22.12+ or 24

No API key is required.

## Run from Visual Studio

1. Open the solution file.
2. Right-click the solution and choose **Configure Startup Projects > Multiple startup projects**.
3. Set `Weather.Api` and `weather-ui` to **Start**.
4. Press **F5**.

## Run from a terminal

Backend:

```bash
cd Weather.Api
dotnet run
```

Frontend, in a second terminal:

```bash
cd weather-ui
npm install
npm start
```

Open the address that `npm start` prints.

## Run the tests

```bash
dotnet test Weather.Tests
```
