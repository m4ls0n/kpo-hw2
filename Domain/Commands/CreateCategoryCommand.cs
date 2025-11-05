using FinancePatternsApp.Domain.Entities;
using FinancePatternsApp.Domain.Enums;
using FinancePatternsApp.Domain.Services;

namespace FinancePatternsApp.Domain.Commands
{
    /// <summary>команда создания категории</summary>
    public sealed class CreateCategoryCommand : ICommand<Category>
    {
        private readonly FinanceFacade _facade;
        private readonly string _name;
        private readonly FlowType _type;
        public string Name => nameof(CreateCategoryCommand);

        /// <summary>конструктор</summary>
        public CreateCategoryCommand(FinanceFacade f, string n, FlowType t)
        {
            _facade = f;
            _name = n;
            _type = t;
        }
        public Category Execute() => _facade.CreateCategory(_name, _type);
    }
}