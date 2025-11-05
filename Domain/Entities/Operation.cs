using System.Text.Json.Serialization;
using FinancePatternsApp.Domain.Enums;

namespace FinancePatternsApp.Domain.Entities
{
    /// <summary>
    /// финансовая операция на счёте в категории: сумма, дата, описание
    /// сумма всегда положительная, знак определяется типом
    /// </summary>
    public sealed class Operation
    {
        public Guid Id { get; }
        public Guid BankAccountId { get; }
        public Guid CategoryId { get; }
        public FlowType Type { get; }
        public decimal Amount { get; }
        public DateOnly Date { get; }
        public string? Description { get; }

        /// <summary>конструктор</summary>
        public Operation(Guid id, Guid bankAccountId, Guid categoryId, FlowType type, decimal amount, DateOnly date, string? description)
        {
            Id = id;
            BankAccountId = bankAccountId;
            CategoryId = categoryId;
            Type = type;
            Amount = amount;
            Date = date;
            Description = description;
        }

        /// <summary>создать новую операцию</summary>
        public Operation(Guid bankAccountId, Guid categoryId, FlowType type, decimal amount, DateOnly date, string? description=null) : this(Guid.NewGuid(), bankAccountId, categoryId, type, amount, date, description) {}
    }
}