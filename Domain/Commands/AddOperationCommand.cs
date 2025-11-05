using FinancePatternsApp.Domain.Entities;
using FinancePatternsApp.Domain.Enums;
using FinancePatternsApp.Domain.Services;

namespace FinancePatternsApp.Domain.Commands
{
    /// <summary>команда добавления операции</summary>
    public sealed class AddOperationCommand : ICommand<Operation>
    {
        private readonly FinanceFacade _facade;
        private readonly Guid _accId, _catId;
        private readonly FlowType _type;
        private readonly decimal _amount;
        private readonly DateOnly _date;
        private readonly string? _desc;
        public string Name => nameof(AddOperationCommand);

        /// <summary>конструктор</summary>
        public AddOperationCommand(FinanceFacade f, Guid a, Guid c, FlowType t, decimal amount, DateOnly date, string? d = null)
        {
            _facade = f;
            _accId = a;
            _catId = c;
            _type = t;
            _amount = amount;
            _date = date;
            _desc = d;
        }

        public Operation Execute() => _facade.AddOperation(_accId, _catId, _type, _amount, _date, _desc);
    }
}