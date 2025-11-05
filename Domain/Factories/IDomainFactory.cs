using FinancePatternsApp.Domain.Entities;
using FinancePatternsApp.Domain.Enums;

namespace FinancePatternsApp.Domain.Factories
{
    /// <summary>абстракция фабрики по созданию доменных объектов с валидацией инвариантов</summary>
    public interface IDomainFactory
    {
        /// <summary>создать операцию с проверками (существование счёта/категории, корректность типа и суммы)</summary>
        Operation CreateOperation(Guid accountId, Guid categoryId, FlowType type, decimal amount, DateOnly date, string? description = null);

        /// <summary>создать счёт</summary>
        BankAccount CreateAccount(string name);

        /// <summary>создать категорию</summary>
        Category CreateCategory(string name, FlowType type);
    }
}