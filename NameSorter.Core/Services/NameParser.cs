using NameSorter.Core.Interfaces;
using NameSorter.Core.Models;

namespace NameSorter.Core.Services
{
    public class NameParser : INameParser
    {
        public Person Parse(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Name cannot be empty or whitespace.", nameof(fullName));

            string[] nameParts = fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (nameParts.Length < 2)
                throw new ArgumentException($"Invalid name format: '{fullName}'. A name must have at least one given name and one last name.", nameof(fullName));

            if (nameParts.Length > 4)
                throw new ArgumentException($"Invalid name format: '{fullName}'. A name can have at most three given names and one last name.", nameof(fullName));

            string[] givenNames = nameParts.Take(nameParts.Length - 1).ToArray();
            string lastName = nameParts.Last();

            return new Person(givenNames, lastName);
        }
    }
}