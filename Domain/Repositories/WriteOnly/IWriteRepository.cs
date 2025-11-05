namespace FinancePatternsApp.Domain.Repositories
{
    /// <summary>интерфейс операций записи в репозиторий</summary>
    public interface IWriteRepository<T>
    {
        /// <summary>добавить сущность</summary>
        void Add(T entity);

        /// <summary>обновить сущность</summary>
        void Update(T entity);

        /// <summary>удалить по id</summary>
        void Delete(Guid id);
    }
}