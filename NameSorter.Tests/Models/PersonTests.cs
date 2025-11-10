using Xunit;
using NameSorter.Core.Models;

namespace NameSorter.Tests.Models
{
    public class PersonTests
    {
        [Fact]
        public void Constructor_WithValidInput_CreatesPerson()
        {
            var givenNames = new[] { "John", "Paul" };
            var lastName = "Smith";

            var person = new Person(givenNames, lastName);

            Assert.Equal(givenNames, person.GivenNames);
            Assert.Equal(lastName, person.LastName);
            Assert.Equal("John Paul Smith", person.FullName);
        }

        [Fact]
        public void Constructor_WithNoGivenNames_ThrowsArgumentException()
        {
            var givenNames = new string[] { };
            var lastName = "Smith";

            Assert.Throws<ArgumentException>(() => new Person(givenNames, lastName));
        }

        [Fact]
        public void Constructor_WithMoreThanThreeGivenNames_ThrowsArgumentException()
        {
            var givenNames = new[] { "John", "Paul", "George", "Ringo" };
            var lastName = "Smith";

            Assert.Throws<ArgumentException>(() => new Person(givenNames, lastName));
        }

        [Fact]
        public void Constructor_WithEmptyLastName_ThrowsArgumentException()
        {
            var givenNames = new[] { "John" };
            var lastName = "";

            Assert.Throws<ArgumentException>(() => new Person(givenNames, lastName));
        }

        [Fact]
        public void CompareTo_SortsByLastNameFirst()
        {
            var person1 = new Person(new[] { "John" }, "Smith");
            var person2 = new Person(new[] { "Jane" }, "Adams");

            int result = person1.CompareTo(person2);

            Assert.True(result > 0); 
        }

        [Fact]
        public void CompareTo_WithSameLastName_SortsByGivenNames()
        {
            var person1 = new Person(new[] { "Zoe" }, "Smith");
            var person2 = new Person(new[] { "Aaron" }, "Smith");

            int result = person1.CompareTo(person2);

            Assert.True(result > 0);
        }

        [Fact]
        public void CompareTo_WithSameNames_ReturnsZero()
        {
            var person1 = new Person(new[] { "John" }, "Smith");
            var person2 = new Person(new[] { "John" }, "Smith");

            int result = person1.CompareTo(person2);

            Assert.Equal(0, result);
        }

    }
}