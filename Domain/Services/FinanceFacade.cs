using FinancePatternsApp.Domain.Entities;
using FinancePatternsApp.Domain.Enums;
using FinancePatternsApp.Domain.Factories;
using FinancePatternsApp.Domain.Repositories;
using FinancePatternsApp.Domain.Services.Analytics;

namespace FinancePatternsApp.Domain.Services
{
    /// <summary>
    /// фасад над доменной моделью и репозиториями, инкапсулирует сценарии и корректно обновляет баланс при изменениях операций
    /// </summary>
    public sealed class FinanceFacade
    {
        private readonly IAccountRepository _accounts;
        private readonly ICategoryRepository _categories;
        private readonly IOperationRepository _operations;
        private readonly IDomainFactory _factory;
        private readonly IAnalyticsService _analytics;

        /// <summary>конструктор</summary>
        public FinanceFacade(IAccountRepository a, ICategoryRepository c, IOperationRepository o, IDomainFactory f, IAnalyticsService an)
        {
            _accounts = a;
            _categories = c;
            _operations = o;
            _factory = f;
            _analytics = an;
        }

        /// <summary>создать счёт</summary>
        public BankAccount CreateAccount(string name)
        {
            var acc = _factory.CreateAccount(name);
            _accounts.Add(acc);
            return acc;
        }

        /// <summary>переименовать счёт</summary>
        public void RenameAccount(Guid id, string newName)
        {
            var acc = _accounts.GetById(id) ?? throw new InvalidOperationException();
            acc.Rename(newName);
            _accounts.Update(acc);
        }

        /// <summary>удалить счёт</summary>
        public void DeleteAccount(Guid id) => _accounts.Delete(id);

        /// <summary>создать категорию</summary>
        public Category CreateCategory(string name, FlowType type)
        {
            var cat = _factory.CreateCategory(name, type);
            _categories.Add(cat);
            return cat;
        }

        /// <summary>переименовать категорию</summary>
        public void RenameCategory(Guid id, string newName)
        {
            var c = _categories.GetById(id) ?? throw new InvalidOperationException();
            c.Rename(newName);
            _categories.Update(c); 
        }

        /// <summary>удалить категорию</summary>
        public void DeleteCategory(Guid id) => _categories.Delete(id);

        /// <summary>добавить операцию и обновить баланс соответствующего счёта</summary>
        public Operation AddOperation(Guid accId, Guid catId, FlowType type, decimal amount, DateOnly date, string? d=null)
        {
            var op = _factory.CreateOperation(accId, catId, type, amount, date, d);
            _operations.Add(op);
            var acc = _accounts.GetById(accId)!;
            var signed = (type == FlowType.Expense ? -1 : 1) * amount;
            acc.Apply(signed);
            _accounts.Update(acc);
            return op;
        }

        /// <summary>удалить операцию с корректировкой баланса</summary>
        public void DeleteOperation(Guid id)
        {
            var op = _operations.GetById(id) ?? throw new InvalidOperationException();
            var acc = _accounts.GetById(op.BankAccountId)!;
            var signed = (op.Type == FlowType.Expense ? -1 : 1) * op.Amount;
            acc.Apply(-signed);
            _accounts.Update(acc);
            _operations.Delete(id);
        }

        /// <summary>обновить операцию и откатить/применить эффект на балансе</summary>
        public void UpdateOperation(Guid id, Guid accId, Guid catId, FlowType type, decimal amount, DateOnly date, string? d=null)
        {
            var old = _operations.GetById(id) ?? throw new InvalidOperationException();
            var accOld = _accounts.GetById(old.BankAccountId)!;
            var signedOld = (old.Type == FlowType.Expense ? -1 : 1) * old.Amount;
            accOld.Apply(-signedOld);
            _accounts.Update(accOld);

            var updated = _factory.CreateOperation(accId,catId,type,amount,date,d);
            updated = new Operation(id, updated.BankAccountId, updated.CategoryId, updated.Type, updated.Amount, updated.Date, updated.Description);
            _operations.Update(updated);

            var accNew = _accounts.GetById(accId)!;
            var signedNew = (type == FlowType.Expense ? -1 : 1) * amount;
            accNew.Apply(signedNew);
            _accounts.Update(accNew);
        }

        /// <summary>сводка по счёту за период</summary>
        public Analytics.BalanceSummary Summary(Guid accountId, DateOnly from, DateOnly to) => _analytics.Summary(accountId, from, to);

        /// <summary>группировка сумм по категориям</summary>
        public IReadOnlyDictionary<Guid, decimal> GroupByCategory(Guid accountId, DateOnly from, DateOnly to, FlowType type) => _analytics.GroupByCategory(accountId, from, to, type);

        /// <summary>получить счёт по id</summary>
        public BankAccount? GetAccount(Guid id) => _accounts.GetById(id);

        /// <summary>получить категорию по id</summary>
        public Category? GetCategory(Guid id) => _categories.GetById(id);

        /// <summary>все категории</summary>
        public IReadOnlyList<Category> AllCategories() => _categories.GetAll();

        /// <summary>все операции</summary>
        public IReadOnlyList<Operation> AllOperations() => _operations.GetAll();

        /// <summary>все счета</summary>
        public IReadOnlyList<BankAccount> AllAccounts() => _accounts.GetAll();
    }
}