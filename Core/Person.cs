namespace Core
{
    abstract public class Person
    {
        protected Person(int id, IName name, DateTime birthDate)
        {
            Name = name;
            Id = id;
            BirthDate = birthDate;
        }

        public int Id { get; }

        public IName Name { get; set; }

        public DateTime BirthDate { get; }
    }
}
