using HistoricalWeather.Api;

namespace HistoricalWeather.Tests
{
    public class DateParserTests
    {
        [Theory]
        [InlineData("02/27/2021", 2021, 2, 27)]
        [InlineData("June 2, 2022", 2022, 6, 2)]
        [InlineData("Jul-13-2020", 2020, 7, 13)]
        public void ParseAcceptsSupportedDateFormats(
            string input,
            int year,
            int month,
            int day)
        {
            var result = DateParser.Parse([input]);

            Assert.Empty(result.Errors);
            Assert.Equal([new DateOnly(year, month, day)], result.ValidDates);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("\t")]
        public void ParseIgnoresBlankLines(string input)
        {
            var result = DateParser.Parse([input]);

            Assert.Empty(result.ValidDates);
            Assert.Empty(result.Errors);
        }

        [Fact]
        public void ParseRejectsApril31()
        {
            var result = DateParser.Parse(["April 31, 2022"]);

            Assert.Empty(result.ValidDates);
            var error = Assert.Single(result.Errors);
            Assert.Equal("April 31, 2022", error.Input);
            Assert.Equal("Invalid date or unsupported format", error.Message);
        }

        [Fact]
        public void ParseCoversDatesFile()
        {
            var lines = File.ReadAllLines("dates.txt");

            var result = DateParser.Parse(lines);

            Assert.Equal(
                [
                    new DateOnly(2021, 2, 27),
                    new DateOnly(2022, 6, 2),
                    new DateOnly(2020, 7, 13)
                ],
                result.ValidDates);

            var error = Assert.Single(result.Errors);
            Assert.Equal("April 31, 2022", error.Input);
        }
    }
}
