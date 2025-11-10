using NameSorter.Core.Interfaces;

namespace NameSorter.Core.Services
{
    public class FileService : IFileService
    {
        public IEnumerable<string> ReadLines(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be empty.", nameof(filePath));

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File not found: {filePath}");

            return File.ReadAllLines(filePath)
                .Where(line => !string.IsNullOrWhiteSpace(line));
        }

        public void WriteLines(string filePath, IEnumerable<string> lines)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be empty.", nameof(filePath));

            if (lines == null)
                throw new ArgumentNullException(nameof(lines));

            File.WriteAllLines(filePath, lines);
        }
    }
}