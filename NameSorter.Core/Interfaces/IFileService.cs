namespace NameSorter.Core.Interfaces
{
    public interface IFileService
    {
        IEnumerable<string> ReadLines(string filePath);
        void WriteLines(string filePath, IEnumerable<string> lines);
    }
}