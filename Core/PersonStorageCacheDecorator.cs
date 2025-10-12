namespace Core
{
    public class PersonStorageCacheDecorator : IPersonStorage
    {
        private readonly IPersonStorage personStorage;
        private readonly Dictionary<int, Person> _cache = new();
        public IReadOnlyDictionary<int, Person> Cache => _cache;

        public PersonStorageCacheDecorator(IPersonStorage personStorage)
        {
            this.personStorage = personStorage;
        }

        public Person GetPersonById(int id)
        {
            if (_cache.ContainsKey(id))
            {
                return _cache[id];
            }

            var result = personStorage.GetPersonById(id);
            _cache[id] = result;

            return result;
        }
    }
}
