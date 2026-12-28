# Copilot Instructions

## Repository overview

- This is a full-stack historical weather exercise.
- `HistorialWeatherExercise/` is the ASP.NET Core .NET 10 API project named `HistoricalWeather.Api`.
- `HistoricalWeather.Tests/` contains xUnit tests.
- `HistoricalWeather-UI/` is the Angular frontend.
- `HistoricalWeatherExercise.slnx` is the solution file.
- Open-Meteo supplies Dallas historical weather data; no API key is required.

## Backend guidelines

- Keep production code in the `HistoricalWeather.Api` namespace.
- Use C# idioms supported by .NET 10 and nullable-reference-type annotations.
- Register services and typed clients through ASP.NET Core dependency injection in `Program.cs`.
- Store configuration in `appsettings.json` or options classes; do not hard-code environment-specific values in production logic.
- For HTTP calls, prefer typed `HttpClient` classes and accept `CancellationToken` parameters on async operations.
- Treat missing API fields, unsuccessful responses, and malformed JSON as missing data unless the request explicitly requires a different behavior.
- Do not change `DateParser` unless the user explicitly asks for it.

## Frontend guidelines

- Keep Angular 20 conventions in `HistoricalWeather-UI/`.
- Use existing Angular modules, components, services, and scripts rather than introducing a separate frontend framework.
- Run frontend formatting and tests through the scripts in `package.json`.

## Testing guidelines

- Add or update xUnit tests for behavior changes in `HistoricalWeather.Tests/`.
- Use clear `Fact` and `Theory` test names and assertions that verify observable behavior.
- When tests need project files, copy them with the test project or locate them relative to the test output.
- Do not modify or replace existing passing tests merely to make an implementation pass.

## Validation

- Prefer the narrowest relevant build or test command.
- Backend build: `dotnet build HistoricalWeatherExercise.slnx`
- Test suite: `dotnet test HistoricalWeather.Tests/HistoricalWeather.Tests.csproj`
- Frontend tests: in `HistoricalWeather-UI/`, use `npm test` if the script is available.
- Report build or test failures with the relevant error rather than hiding or suppressing them.
