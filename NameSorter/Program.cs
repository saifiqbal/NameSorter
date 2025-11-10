using NameSorter.Core.Interfaces;
using NameSorter.Core.Services;

namespace NameSorter
{
    class Program
    {
        private const string OutputFileName = "sorted-names-list.txt";

        static int Main(string[] args)
        {
            try
            {
                // Validate command line arguments
                if (args.Length == 0)
                {
                    Console.WriteLine("Error: No input file specified.");
                    Console.WriteLine("Usage: name-sorter <input-file-path>");
                    Console.WriteLine("Example: name-sorter ./unsorted-names-list.txt");
                    return 1;
                }

                string inputFilePath = args[0];

                // Setup dependencies...
                IFileService fileService = new FileService();
                INameParser nameParser = new NameParser();
                INameSorterService nameSorterService = new NameSorterService(fileService, nameParser);

                // Sort names from file...
                var sortedPeople = nameSorterService.SortNamesFromFile(inputFilePath);

                // Convert to strings for output...
                var sortedNames = sortedPeople.Select(p => p.FullName).ToList();

                // Print to console....
                foreach (var name in sortedNames)
                {
                    Console.WriteLine(name);
                }

                string outputFilePath = Path.Combine(Directory.GetCurrentDirectory(), OutputFileName);
                fileService.WriteLines(outputFilePath, sortedNames);

                return 0;
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return 1;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return 1;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
                return 1;
            }
        }
    }
}