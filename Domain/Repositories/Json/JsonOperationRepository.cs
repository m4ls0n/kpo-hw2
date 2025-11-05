using FinancePatternsApp.Domain.Entities;

namespace FinancePatternsApp.Domain.Repositories
{
    /// <summary>JSON реализация <see cref="IOperationRepository"/></summary>
    public sealed class JsonOperationRepository : JsonFileRepository<Operation>, IOperationRepository
    {
        /// <summary>конструктор</summary>
        public JsonOperationRepository(string file) : base(file, o => o.Id) {}
    }
}