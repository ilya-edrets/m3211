using static Core.AddStudentResultType;

namespace Core
{
    public class Group
    {
        private int MAX_STUDENTS = 30;

        public Group(int id, string name)
        {
            Id = id > 0 ? id : throw new ArgumentException("Must be positive", nameof(id));
            Name = !string.IsNullOrWhiteSpace(name) ? name : throw new ArgumentException("Must contain a value", nameof(name));
            Students = new List<Student>();
        }

        public int Id { get; }

        public string Name { get; }

        public List<Student> Students { get; }

        public Student? Captian { get; private set; }

        public AddStudentResultType AddStudent(Student student)
        {
            if (Students.Count >= MAX_STUDENTS)
            {
                return new MaxStudentsError { MaxCount = MAX_STUDENTS };
            }

            if(Students.MyAny(x => x.Id == student.Id))
            {
                return new StudentAlreadyAdded(student);
            }

            student.Group = this;
            Students.Add(student);

            return new SuccessResult();
        }

        public void SetCaptain(Student student)
        {
            if(!Students.Contains(student))
            {
                throw new ArgumentException("Student is not a member of the group");
            }

            Captian = student;
        }
    }

    public abstract class AddStudentResultType {
        public sealed class MaxStudentsError : AddStudentResultType
        {
            public int MaxCount { get; set; }
        }

        public sealed class StudentAlreadyAdded(Student student) : AddStudentResultType;

        public sealed class SuccessResult : AddStudentResultType { }

    }
}
