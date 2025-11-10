using NameSorter.Core.Models;

namespace NameSorter.Core.Interfaces
{
    public interface INameSorterService
    {
        IEnumerable<Person> SortNamesFromFile(string inputFilePath);
    }
}