using FinancePatternsApp.Domain.Entities;
using FinancePatternsApp.Domain.Services;

namespace FinancePatternsApp.Domain.Commands
{
    /// <summary>команда создания счёта</summary>
    public sealed class CreateAccountCommand : ICommand<BankAccount>
    {
        private readonly FinanceFacade _facade;
        private readonly string _name;
        public string Name => nameof(CreateAccountCommand);

        /// <summary>конструктор</summary>
        public CreateAccountCommand(FinanceFacade f, string n)
        {
            _facade = f;
            _name = n;
        }

        public BankAccount Execute() => _facade.CreateAccount(_name);
    }
}