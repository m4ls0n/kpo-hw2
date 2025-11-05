using FinancePatternsApp.Domain.Entities;

namespace FinancePatternsApp.Domain.Repositories
{
    /// <summary>In-memory версия <see cref="IOperationRepository"/></summary>
    public sealed class InMemoryOperationRepository : InMemoryRepository<Operation>, IOperationRepository
    {
        /// <summary>конструктор</summary>
        public InMemoryOperationRepository() : base(o => o.Id) {}
    }
}