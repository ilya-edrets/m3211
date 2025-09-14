namespace Core
{
    public class Teacher : Person
    {
        public Teacher(int id, IName name, DateTime birthDate)
            : base(id, name, birthDate)
        {
        }
    }
}
