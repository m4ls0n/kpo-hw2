using FinancePatternsApp.Domain.Entities;

namespace FinancePatternsApp.Domain.Repositories
{
    /// <summary>In-memory версия <see cref="ICategoryRepository"/></summary>
    public sealed class InMemoryCategoryRepository : InMemoryRepository<Category>, ICategoryRepository
    {
        /// <summary>конструктор</summary>
        public InMemoryCategoryRepository() : base(c => c.Id) {}
    }
}