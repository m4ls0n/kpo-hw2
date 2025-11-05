namespace FinancePatternsApp.Domain.Repositories
{
    /// <summary>полнофункциональный репозиторий (чтение + запись)</summary>
    public interface IRepository<T> : IReadRepository<T>, IWriteRepository<T> {}
}