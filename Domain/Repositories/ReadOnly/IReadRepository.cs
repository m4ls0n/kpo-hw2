namespace FinancePatternsApp.Domain.Repositories
{
    /// <summary>интерфейс только для чтения из репозитория</summary>
    public interface IReadRepository<T>
    {
        /// <summary>получить сущность по id</summary>
        T? GetById(Guid id);

        /// <summary>получить все сущности</summary>
        IReadOnlyList<T> GetAll();
    }
}