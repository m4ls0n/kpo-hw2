using FinancePatternsApp.Domain.Entities;
using FinancePatternsApp.Domain.Enums;
using FinancePatternsApp.Domain.Repositories;

namespace FinancePatternsApp.Domain.Factories
{
    /// <summary>конкретная фабрика доменных объектов</summary>
    public sealed class DomainFactory : IDomainFactory
    {
        private readonly IAccountRepository _accounts;
        private readonly ICategoryRepository _categories;

        /// <summary>конструктор</summary>
        public DomainFactory(IAccountRepository accounts, ICategoryRepository categories)
        {
            _accounts = accounts;
            _categories = categories;
        }

        public Operation CreateOperation(Guid accountId, Guid categoryId, FlowType type, decimal amount, DateOnly date, string? description=null)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Amount must be positive");
            }
            var acc = _accounts.GetById(accountId) ?? throw new InvalidOperationException("Account not found");
            var cat = _categories.GetById(categoryId) ?? throw new InvalidOperationException("Category not found");
            if (cat.Type != type)
            {
                throw new InvalidOperationException("Category type must match operation type");
            }
            return new Operation(accountId, categoryId, type, amount, date, description);
        }

        public BankAccount CreateAccount(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Account name required");
            }
            return new BankAccount(name.Trim());
        }

        public Category CreateCategory(string name, FlowType type)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Category name required");
            }
            return new Category(name.Trim(), type);
        }
    }
}