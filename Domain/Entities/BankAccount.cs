using System.Text.Json.Serialization;

namespace FinancePatternsApp.Domain.Entities
{
    /// <summary>
    /// банковский счёт пользователя, хранит имя и текущий баланс
    /// баланс изменяется только через <see cref="Apply(decimal)"/>.
    /// </summary>
    public sealed class BankAccount
    {
        public Guid Id { get; }
        public string Name { get; private set; }
        public decimal Balance { get; private set; }

        /// <summary>конструктор</summary>
        public BankAccount(Guid id, string name, decimal balance)
        {
            Id = id;
            Name = name;
            Balance = balance;
        }

        /// <summary>создать новый счёт с нулевым балансом</summary>
        public BankAccount(string name) : this(Guid.NewGuid(), name, 0m) {}

        /// <summary>переименовать счёт</summary>
        public void Rename(string newName)
        {
            if (!string.IsNullOrWhiteSpace(newName))
            {
                Name = newName;
            }
        }

        /// <summary>применить изменение баланса (может быть отрицательное либо положительное)</summary>
        public void Apply(decimal signedAmount) => Balance += signedAmount;
    }
}