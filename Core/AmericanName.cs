namespace Core
{
    public class AmericanName : IName
    {
        public string FisrtName { get; set; }

        public string SecondName { get; set; }

        public string LastName { get; set; }

        public AmericanName(string firstName, string secondName, string lastName)
        {
            FisrtName = firstName;
            SecondName = secondName;
            LastName = lastName;
        }

        public string GetFriendlyName()
        {
            return FisrtName + " " + LastName;
        }

        public string GetFullName()
        {
            return FisrtName + " " + SecondName + " " + LastName;
        }
    }
}
