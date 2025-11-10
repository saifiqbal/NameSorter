
namespace NameSorter.Core.Models
{
    public class Person : IComparable<Person>
    {
        public string[] GivenNames { get; }
        public string LastName { get; }

        public Person(string[] givenNames, string lastName)
        {
            if (givenNames == null || givenNames.Length == 0)
                throw new ArgumentException("A person must have at least one given name.", nameof(givenNames));
            
            if (givenNames.Length > 3)
                throw new ArgumentException("A person cannot have more than three given names.", nameof(givenNames));
            
            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Last name cannot be empty.", nameof(lastName));

            GivenNames = givenNames;
            LastName = lastName;
        }

        public string FullName => $"{string.Join(" ", GivenNames)} {LastName}";

        /// <summary>
        /// Compares person from another person for sorting purpose.
        /// Sorts by last name first, then by given names in order.
        /// </summary>
        public int CompareTo(Person? other)
        {
            if (other == null) return 1;

            //Last name comparison 
            int lastNameComparison = string.Compare(LastName, other.LastName, StringComparison.OrdinalIgnoreCase);
            if (lastNameComparison != 0)
                return lastNameComparison;

            //given names compariosn
            int minLength = Math.Min(GivenNames.Length, other.GivenNames.Length);
            for (int i = 0; i < minLength; i++)
            {
                int givenNameComparison = string.Compare(GivenNames[i], other.GivenNames[i], StringComparison.OrdinalIgnoreCase);
                if (givenNameComparison != 0)
                    return givenNameComparison;
            }

            // If all compared given names are equal the person with fewer given names comes first ....
            return GivenNames.Length.CompareTo(other.GivenNames.Length);
        }

        public override string ToString() => FullName;
    }
}