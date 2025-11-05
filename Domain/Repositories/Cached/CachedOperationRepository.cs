using FinancePatternsApp.Domain.Entities;

namespace FinancePatternsApp.Domain.Repositories
{
    /// <summary>кеширующий адаптер для операций</summary>
    public sealed class CachedOperationRepository : CachedRepositoryProxy<Operation>, IOperationRepository
    {
        /// <summary>конструктор</summary>
        public CachedOperationRepository(IOperationRepository inner) : base(inner, o=>o.Id) {}
    }
}