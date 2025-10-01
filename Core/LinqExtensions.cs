namespace Core
{
    public static class LinqExtensions
    {
        // Пример реализации extension-метода для типа IEnumerable<T>
        // Повторяет реализацию библиотечного метода Any() из Linq
        public static bool MyAny<T>(this IEnumerable<T> values, Func<T, bool> predicate)
        {
            // enumerator это встроенная в язык и платформу
            // реализация поведенческого паттерна Итератор
            var enumerator = values.GetEnumerator();
            while(enumerator.MoveNext())
            {
                if(predicate(enumerator.Current))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
