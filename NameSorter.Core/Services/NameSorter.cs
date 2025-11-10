using NameSorter.Core.Interfaces;
using NameSorter.Core.Models;

namespace NameSorter.Core.Services
{
    public class NameSorterService : INameSorterService
    {
        private readonly IFileService _fileService;

        private readonly INameParser _nameParser;

        public NameSorterService(IFileService fileService, INameParser nameParser)
        {
            _fileService = fileService ?? throw new ArgumentNullException(nameof(fileService));

            _nameParser = nameParser ?? throw new ArgumentNullException(nameof(nameParser));
        }

        public IEnumerable<Person> SortNamesFromFile(string inputFilePath)
        {
            if (string.IsNullOrWhiteSpace(inputFilePath))
                throw new ArgumentException("Input file path cannot be empty.", nameof(inputFilePath));

            var nameLines = _fileService.ReadLines(inputFilePath);


            var people = nameLines.Select(line => _nameParser.Parse(line)).ToList();


            people.Sort();

            return people;
        }
    }
}