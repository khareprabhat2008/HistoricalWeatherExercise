

using System.Globalization;

namespace HistoricalWeather.Api
{
    public record InvalidDate(string Input, string Message);

    public record DateParseResult(
    IReadOnlyList<DateOnly> ValidDates,
    IReadOnlyList<InvalidDate> Errors);
    public class DateParser
    {
        private static readonly string[] Formats =
    [
        "MM/dd/yyyy",     // 02/27/2021
        "MMMM d, yyyy",   // June 2, 2022
        "MMM-dd-yyyy"     // Jul-13-2020
    ];

        public static DateParseResult Parse(IEnumerable<string> lines)
        {
            var validDates = new List<DateOnly>();
            var errors = new List<InvalidDate>();

            foreach (var line in lines)
            {
                var input = line.Trim();
                if (input.Length == 0) continue;

                if (!DateOnly.TryParseExact(input, Formats, CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out var date))
                {
                    errors.Add(new InvalidDate(input, "Invalid date or unsupported format"));
                }
                else if (!validDates.Contains(date))
                {
                    validDates.Add(date);
                }
            }

            return new DateParseResult(validDates, errors);
        }
    }
}
