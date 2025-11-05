using FinancePatternsApp.Domain.Entities;

namespace FinancePatternsApp.Domain.Repositories
{
    /// <summary>JSON реализация <see cref="ICategoryRepository"/></summary>
    public sealed class JsonCategoryRepository : JsonFileRepository<Category>, ICategoryRepository
    {
        /// <summary>конструктор</summary>
        public JsonCategoryRepository(string file) : base(file, c=>c.Id) {}
    }
}