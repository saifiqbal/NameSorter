using Xunit;
using NameSorter.Core.Services;
using System.IO;

namespace NameSorter.Tests.Integration
{
    public class NameSorterIntegrationTests : IDisposable
    {
        private readonly string _testFilePath;
        private readonly FileService _fileService;
        private readonly NameParser _nameParser;
        private readonly NameSorterService _nameSorterService;

        public NameSorterIntegrationTests()
        {
            _testFilePath = Path.Combine(Path.GetTempPath(), $"test-{Guid.NewGuid()}.txt");
            _fileService = new FileService();
            _nameParser = new NameParser();
            _nameSorterService = new NameSorterService(_fileService, _nameParser);
        }

        [Fact]
        public void FullWorkflow_WithSampleData_SortsCorrectly()
        {
            var unsortedNames = new[]
            {
                "Janet Parsons",
                "Vaughn Lewis",
                "Adonis Julius Archer",
                "Shelby Nathan Yoder",
                "Marin Alvarez",
                "London Lindsey",
                "Beau Tristan Bentley",
                "Leo Gardner",
                "Hunter Uriah Mathew Clarke",
                "Mikayla Lopez",
                "Frankie Conner Ritter"
            };

            File.WriteAllLines(_testFilePath, unsortedNames);

            var expectedOrder = new[]
            {
                "Marin Alvarez",
                "Adonis Julius Archer",
                "Beau Tristan Bentley",
                "Hunter Uriah Mathew Clarke",
                "Leo Gardner",
                "Vaughn Lewis",
                "London Lindsey",
                "Mikayla Lopez",
                "Janet Parsons",
                "Frankie Conner Ritter",
                "Shelby Nathan Yoder"
            };

            var sortedPeople = _nameSorterService.SortNamesFromFile(_testFilePath);
            var sortedNames = sortedPeople.Select(p => p.FullName).ToArray();

            Assert.Equal(expectedOrder, sortedNames);
        }

        [Fact]
        public void FullWorkflow_WithDuplicateLastNames_SortsByGivenNames()
        {
            var unsortedNames = new[]
            {
                "Zoe Smith",
                "Alice Smith",
                "Bob Smith"
            };

            File.WriteAllLines(_testFilePath, unsortedNames);

            var expectedOrder = new[]
            {
                "Alice Smith",
                "Bob Smith",
                "Zoe Smith"
            };

            var sortedPeople = _nameSorterService.SortNamesFromFile(_testFilePath);
            var sortedNames = sortedPeople.Select(p => p.FullName).ToArray();

            Assert.Equal(expectedOrder, sortedNames);
        }

        [Fact]
        public void FullWorkflow_WithMixedGivenNameCounts_SortsCorrectly()
        {
            var unsortedNames = new[]
            {
                "John Paul George Ringo Starr",  // This should fail - too many names
                "Paul McCartney",
                "George Harrison"
            };

            File.WriteAllLines(_testFilePath, unsortedNames);

            Assert.Throws<ArgumentException>(() => 
                _nameSorterService.SortNamesFromFile(_testFilePath).ToList());
        }

        [Fact]
        public void FullWorkflow_WithValidMixedGivenNameCounts_SortsCorrectly()
        {
            var unsortedNames = new[]
            {
                "Ringo Starr",
                "John Winston Lennon",
                "Paul McCartney",
                "George Harrison"
            };

            File.WriteAllLines(_testFilePath, unsortedNames);

            var expectedOrder = new[]
            {
                "George Harrison",
                "John Winston Lennon",
                "Paul McCartney",
                "Ringo Starr"
            };

            var sortedPeople = _nameSorterService.SortNamesFromFile(_testFilePath);
            var sortedNames = sortedPeople.Select(p => p.FullName).ToArray();

            Assert.Equal(expectedOrder, sortedNames);
        }

        public void Dispose()
        {
            if (File.Exists(_testFilePath))
            {
                File.Delete(_testFilePath);
            }
        }
    }
}