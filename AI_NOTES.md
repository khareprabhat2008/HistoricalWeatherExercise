# AI Notes

## AI tools used

GitHub Copilot in Visual Studio was used to help implement and review the weather API, local JSON storage, Angular UI, and project documentation.

## Prompts that helped

- “Write xUnit tests for DateParser covering all four lines in dates.txt, blank lines and April 31, 2022. Don't change DateParser.”
- “In HistoricalWeather.Api, create a typed HttpClient named OpenMeteoClient that gets daily min temp, max temp and precipitation sum for one date from https://archive-api.open-meteo.com/v1/archive. Read the base URL, latitude 32.78 and longitude -96.8 from appsettings.json. Use a 10-second timeout, and return null when data is missing.”
- “In historical-weather-ui, create a WeatherService and a page that loads /api/weather. Show loading and error states, a table of results, and the invalid dates below it. Use signals and @if/@for. Proxy /api to the HTTP port in Weather.Api's launchSettings.json.”

## One AI suggestion that needed correction

An initial Angular test configuration retained a `karmaConfig` option while the project used Angular's `@angular/build:unit-test` builder. Running `npm test` produced a schema-validation error saying `karmaConfig` was not an allowed property. The builder error identified the mismatch; the obsolete Karma-only option was removed, and the existing Vitest-based test setup was used instead. The tests then ran successfully.

## Decisions made with human review

- Kept `DateParser` unchanged and covered its current behavior with tests rather than altering the parser to fit generated expectations.
- Checked the actual Open-Meteo response shape and the configured API port, then aligned the UI proxy and run instructions to those values.
- Chose a small minimum-temperature filter and sortable date/temperature columns to satisfy the UI interaction requirement without adding another dependency or a larger UI framework feature.
- Ran the available builds and tests after changes instead of treating generated code as verified by inspection alone.
