using FinancePatternsApp.Domain.Entities;

namespace FinancePatternsApp.Domain.ImportExport.ExportVisitors
{
    /// <summary>посетитель для обхода данных и генерации экспорта</summary>
    public interface IExportVisitor
    {
        /// <summary>инициализация экспорта</summary>
        void Begin();

        /// <summary>экспорт счёта</summary>
        void Visit(BankAccount account);

        /// <summary>экспорт категории</summary>
        void Visit(Category category);

        /// <summary>экспорт операции</summary>
        void Visit(Operation operation);

        /// <summary>получить финальный текст</summary>
        string End();
    }
}