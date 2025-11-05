using System.Text;
using FinancePatternsApp.Domain.Entities;

namespace FinancePatternsApp.Domain.ImportExport.ExportVisitors
{
    /// <summary>CSV-реализация экспортера</summary>
    public sealed class CsvExportVisitor : IExportVisitor
    {
        private readonly StringBuilder _sb = new();

        public void Begin()
        {
            _sb.AppendLine("#Accounts: id,name,balance");
        }

        public void Visit(BankAccount a) => _sb.AppendLine($"{a.Id},{a.Name},{a.Balance}");

        public void Visit(Category c) => _sb.AppendLine($"#Category:{c.Id},{c.Name},{c.Type}");

        public void Visit(Operation o) => _sb.AppendLine($"#Operation:{o.Id},{o.BankAccountId},{o.CategoryId},{o.Type},{o.Amount},{o.Date},{o.Description}");

        public string End() => _sb.ToString();
    }
}