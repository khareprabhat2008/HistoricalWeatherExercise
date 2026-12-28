# AI Notes

## AI tools used

GitHub Copilot in Visual Studio was used to help implement and review the API, local JSON storage, Angular UI, tests, and documentation. Claude was not used.

## Prompts that helped

- “Write xUnit tests for DateParser covering all four lines in dates.txt, blank lines and April 31, 2022. Don't change DateParser.”
- “In HistoricalWeather.Api, create a typed HttpClient named OpenMeteoClient that gets daily min temp, max temp and precipitation sum for one date from https://archive-api.open-meteo.com/v1/archive. Read the base URL, latitude 32.78 and longitude -96.8 from appsettings.json. Use a 10-second timeout, and return null when data is missing.”
- “In historical-weather-ui, create a WeatherService and a page that loads /api/weather. Show loading and error states, a table of results, and the invalid dates below it. Use signals and @if/@for. Proxy /api to the HTTP port in Weather.Api's launchSettings.json.”

## An AI suggestion that needed correction

An initial Angular test configuration retained a `karmaConfig` option while the project used Angular's `@angular/build:unit-test` builder. Running `npm test` produced a schema-validation error saying `karmaConfig` was not allowed. The builder error revealed the mismatch; the obsolete Karma option was removed and the existing Vitest-based test setup was used instead. The tests then passed.

## Work and decisions I contributed

I defined the acceptance requirements, selected the supplied date inputs and expected invalid-date behavior, and reviewed the generated implementation against the API response shape and project configuration. I chose to keep `DateParser` unchanged, require missing `dates.txt` to produce an explicit error instead of an empty successful response, and use Open-Meteo's `timezone=auto` so the requested date follows Dallas local days. I also selected sorting and a minimum-temperature filter for the UI interaction.

The implementation in this repository was AI-assisted; I am not claiming that source code generated during this session was independently hand-written. I ran the builds and tests and used their failures to identify and correct integration problems. Update this section with any code you personally wrote without AI assistance before submitting, if applicable.
