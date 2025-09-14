namespace Core
{
    public class RussianName : IName
    {
        public RussianName(string firstName, string lastName, string? patronymic)
        {
            FirstName = firstName;
            LastName = lastName;
            Patronymic = patronymic;
        }

        public string GetFriendlyName()
        {
            return FirstName + " " + LastName;
        }

        public string GetFullName()
        {
            return LastName + " " + FirstName + " " + Patronymic;
        }

        public string FirstName { get; }

        public string LastName { get; }

        public string? Patronymic { get; }
    }
}
