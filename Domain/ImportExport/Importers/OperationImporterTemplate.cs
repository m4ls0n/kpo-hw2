using FinancePatternsApp.Domain.Enums;
using FinancePatternsApp.Domain.Services;

namespace FinancePatternsApp.Domain.ImportExport.Importers
{
    /// <summary>
    /// шаблон импорта операций: общий алгоритм вызывает парсер и валидацию, а конкретные форматы реализуются в наследниках
    /// </summary>
    public abstract class OperationImporterTemplate
    {
        /// <summary>фасад для записи операций</summary>
        protected readonly FinanceFacade Facade;

        /// <summary>конструктор</summary>
        protected OperationImporterTemplate(FinanceFacade facade) => Facade = facade;

        /// <summary>DTO для импорта операции</summary>
        public record Dto(Guid accountId, Guid categoryId, FlowType type, decimal amount, DateOnly date, string? description);

        /// <summary>импортировать все DTO из сырой строки</summary>
        public void Import(string raw)
        {
            foreach (var dto in Parse(raw))
            {
                Validate(dto);
                Facade.AddOperation(dto.accountId, dto.categoryId, dto.type, dto.amount, dto.date, dto.description);
            }
        }

        /// <summary>базовая валидация (сумма > 0)</summary>
        protected virtual void Validate(Dto dto)
        {
            if (dto.amount <= 0)
            {
                throw new ArgumentException("Amount must be positive");
            }
        }

        /// <summary>спарсить DTO из конкретного формата</summary>
        protected abstract IEnumerable<Dto> Parse(string raw);
    }
}