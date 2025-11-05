using FinancePatternsApp.Domain.Entities;

namespace FinancePatternsApp.Domain.Repositories
{
    /// <summary>кеширующий адаптер для категорий</summary>
    public sealed class CachedCategoryRepository : CachedRepositoryProxy<Category>, ICategoryRepository
    {
        /// <summary>конструктор</summary>
        public CachedCategoryRepository(ICategoryRepository inner) : base(inner, c=>c.Id) {}
    }
}