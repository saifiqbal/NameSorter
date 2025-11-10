using Xunit;
using Moq;
using NameSorter.Core.Interfaces;
using NameSorter.Core.Services;
using NameSorter.Core.Models;

namespace NameSorter.Tests.Services
{
    public class NameSorterServiceTests
    {
        private readonly Mock<IFileService> _mockFileService;
        private readonly Mock<INameParser> _mockParser;
        private readonly NameSorterService _service;

        public NameSorterServiceTests()
        {
            _mockFileService = new Mock<IFileService>();
            _mockParser = new Mock<INameParser>();
            _service = new NameSorterService(_mockFileService.Object, _mockParser.Object);
        }

        [Fact]
        public void SortNamesFromFile_WithValidInput_ReturnsSortedPeople()
        {
            var inputFilePath = "test.txt";
            var nameLines = new List<string> { "Vaughn Lewis", "Janet Parsons", "Adonis Julius Archer" };
            
            _mockFileService.Setup(fs => fs.ReadLines(inputFilePath)).Returns(nameLines);
            
            _mockParser.Setup(p => p.Parse("Vaughn Lewis"))
                .Returns(new Person(new[] { "Vaughn" }, "Lewis"));
            _mockParser.Setup(p => p.Parse("Janet Parsons"))
                .Returns(new Person(new[] { "Janet" }, "Parsons"));
            _mockParser.Setup(p => p.Parse("Adonis Julius Archer"))
                .Returns(new Person(new[] { "Adonis", "Julius" }, "Archer"));

            var result = _service.SortNamesFromFile(inputFilePath).ToList();

            Assert.Equal(3, result.Count);
            Assert.Equal("Archer", result[0].LastName); 
            Assert.Equal("Lewis", result[1].LastName); 
            Assert.Equal("Parsons", result[2].LastName);
        }

        [Fact]
        public void SortNamesFromFile_WithEmptyFilePath_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => _service.SortNamesFromFile(""));
        }

        [Fact]
        public void Constructor_WithNullFileService_ThrowsArgumentNullException()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => 
                new NameSorterService(null, _mockParser.Object));
        }


    }
}