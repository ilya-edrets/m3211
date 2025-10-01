namespace Core
{
    public static class StudentExtensions
    {
        // Extension-метод для типа Student
        // Как правило экстеншены пишутся для типов, которые объявлены в чужом коде
        // и которые невозможно изменять напрямую
        public static bool IsCaptain(this Student student)
        {
            if (student.Group is null)
            {
                return false;
            }

            return student.Group.Captian == student;
        }
    }
}
