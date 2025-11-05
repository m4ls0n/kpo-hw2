using FinancePatternsApp.Domain.Entities;

namespace FinancePatternsApp.Domain.Repositories
{
    /// <summary>кеширующий адаптер для счетов</summary>
    public sealed class CachedAccountRepository : CachedRepositoryProxy<BankAccount>, IAccountRepository
    {
        /// <summary>конструктор</summary>
        public CachedAccountRepository(IAccountRepository inner) : base(inner, a=>a.Id) {}
    }
}