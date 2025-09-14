namespace Core
{
    public class Student : Person
    {
        public Student(int id, IName name, DateTime birthDate)
            : base(id, name, birthDate)
        {
        }

        public Group? Group { get; set; }
    }
}
