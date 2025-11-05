using System.Collections.Concurrent;

namespace FinancePatternsApp.Domain.Repositories
{
    /// <summary>
    /// простая потокобезопасная in-memory реализация репозитория, идентификатор извлекается из сущности через делегат
    /// </summary>
    public class InMemoryRepository<T> : IRepository<T> where T: class
    {
        /// <summary>внутреннее хранилище</summary>
        protected readonly ConcurrentDictionary<Guid, T> Store = new();

        private readonly Func<T, Guid> _id;

        /// <summary>конструктор</summary>
        public InMemoryRepository(Func<T, Guid> id)
        {
            _id = id;
        }

        public void Add(T e) => Store[_id(e)] = e;

        public void Update(T e) => Store[_id(e)] = e;

        public void Delete(Guid id) => Store.TryRemove(id, out _);

        public T? GetById(Guid id) => Store.TryGetValue(id, out var e) ? e : null;

        public IReadOnlyList<T> GetAll() => Store.Values.ToList();
    }
}