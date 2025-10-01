namespace Core
{
    public class RussianName : IName
    {
        public RussianName(string firstName, string lastName, string? patronymic)
        {
            if (lastName.MyAny(x=>char.IsDigit(x)))
            {
                throw new ArgumentException($"{nameof(lastName)} cointains digits");
            }

            if (lastName.MyAny(x=> char.IsWhiteSpace(x)))
            {
                throw new ArgumentException($"{nameof(lastName)} cointains whitespaces");
            }

            if (char.IsLower(lastName.First()))
            {
                throw new ArgumentException();
            }

            if (lastName.Skip(1).MyAny(x => char.IsUpper(x)))
            {
                throw new ArgumentException();
            }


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
