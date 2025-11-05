using FinancePatternsApp.Domain.Entities;

namespace FinancePatternsApp.Domain.Repositories
{
    /// <summary>JSON реализация <see cref="IAccountRepository"/></summary>
    public sealed class JsonAccountRepository : JsonFileRepository<BankAccount>, IAccountRepository
    {
        /// <summary>конструктор</summary>
        public JsonAccountRepository(string file) : base(file, a=>a.Id) {}
    }
}