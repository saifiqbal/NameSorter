using NameSorter.Core.Models;

namespace NameSorter.Core.Interfaces
{
    public interface INameParser
    {
        Person Parse(string fullName);
    }
}
