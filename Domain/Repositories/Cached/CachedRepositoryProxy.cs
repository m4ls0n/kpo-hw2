namespace FinancePatternsApp.Domain.Repositories
{
    /// <summary>
    /// кеширующий прокси над произвольным репозиторием, загружает все данные при первом обращении
    /// </summary>
    public class CachedRepositoryProxy<T> : IRepository<T> where T: class
    {
        private readonly IRepository<T> _inner;
        private readonly Func<T, Guid> _id;
        private readonly Dictionary<Guid, T> _cache = new();
        private bool _loaded;

        /// <summary>конструктор</summary>
        public CachedRepositoryProxy(IRepository<T> inner, Func<T, Guid> id)
        {
            _inner = inner;
            _id = id;
        }

        private void Ensure()
        {
            if (_loaded)
            {
                return;
            }
            foreach (var e in _inner.GetAll())
            {
                _cache[_id(e)] = e;
            }
            _loaded = true;
        }

        public void Add(T e)
        {
            Ensure();
            _inner.Add(e);
            _cache[_id(e)] = e;
        }

        public void Update(T e)
        {
            Ensure();
            _inner.Update(e);
            _cache[_id(e)] = e;
        }

        public void Delete(Guid id)
        {
            Ensure();
            _inner.Delete(id);
            _cache.Remove(id);
        }

        public T? GetById(Guid id)
        {
            Ensure();
            return _cache.TryGetValue(id, out var e) ? e : null;
        }

        public IReadOnlyList<T> GetAll()
        {
            Ensure();
            return _cache.Values.ToList();
        }
    }
}