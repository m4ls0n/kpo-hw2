using FinancePatternsApp.Domain.Entities;

namespace FinancePatternsApp.Domain.Repositories
{
    /// <summary>In-memory версия <see cref="IAccountRepository"/></summary>
    public sealed class InMemoryAccountRepository : InMemoryRepository<BankAccount>, IAccountRepository
    {
        /// <summary>конструктор</summary>
        public InMemoryAccountRepository() : base(a => a.Id) {}
    }
}