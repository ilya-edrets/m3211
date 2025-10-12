using Core;

namespace UnitTests
{
    public class GroupTests
    {
        [Fact]
        public void ShouldReturnErrorWhenAddStudentOverLimit()
        {
            // arrange
            var group = new Group(3211, "M3211");

            // заполняем группу по максимуму
            for (int i = 0; i < 30; i++)
            {
                var name = new RussianName("A", "B", "C");
                var birthDate = DateTime.Now.AddYears(-18); // 18 лет назад от текущей даты
                var student = new Student(i, name, birthDate);
                group.AddStudent(student);
            }

            // act
            // пробуем добавить еще одного студента
            var lastStudent = new Student(100, new RussianName("A", "B", "C"), DateTime.Now.AddYears(-18));
            var result = group.AddStudent(lastStudent);

            // assert
            // проверяем, что добавление завершилось ошибкой
            Assert.IsType<AddStudentResultType.MaxStudentsError>(result);
        }
    }
}
