using Xunit;
using NameSorter.Core.Services;

namespace NameSorter.Tests.Services
{
    public class NameParserTests
    {
        private readonly NameParser _parser;

        public NameParserTests()
        {
            _parser = new NameParser();
        }

        [Theory]
        [InlineData("Janet Parsons", new[] { "Janet" }, "Parsons")]
        [InlineData("Vaughn Lewis", new[] { "Vaughn" }, "Lewis")]
        [InlineData("Adonis Julius Archer", new[] { "Adonis", "Julius" }, "Archer")]
        [InlineData("Hunter Uriah Mathew Clarke", new[] { "Hunter", "Uriah", "Mathew" }, "Clarke")]
        public void Parse_WithValidName_ReturnsPerson(string fullName, string[] expectedGivenNames, string expectedLastName)
        {
            var person = _parser.Parse(fullName);
            Assert.Equal(expectedGivenNames, person.GivenNames);
            Assert.Equal(expectedLastName, person.LastName);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void Parse_WithEmptyOrWhitespace_ThrowsArgumentException(string input)
        {
            Assert.Throws<ArgumentException>(() => _parser.Parse(input));
        }

        [Fact]
        public void Parse_WithSingleWord_ThrowsArgumentException()
        {
            string singleWord = "Parsons";

            var exception = Assert.Throws<ArgumentException>(() => _parser.Parse(singleWord));
            Assert.Contains("at least one given name and one last name", exception.Message);
        }

        [Fact]
        public void Parse_WithMoreThanFourWords_ThrowsArgumentException()
        {
            string tooManyNames = "One Two Three Four Five";

            var exception = Assert.Throws<ArgumentException>(() => _parser.Parse(tooManyNames));
            Assert.Contains("at most three given names", exception.Message);
        }
    }
}