using System.Text.Json;
using FinancePatternsApp.Domain.Entities;

namespace FinancePatternsApp.Domain.ImportExport.ExportVisitors
{
    /// <summary>JSON-реализация экспортера</summary>
    public sealed class JsonExportVisitor : IExportVisitor
    {
        private readonly List<BankAccount> _acc = new();
        private readonly List<Category> _cat = new();
        private readonly List<Operation> _ops = new();

        public void Begin() {}

        public void Visit(BankAccount a) => _acc.Add(a);

        public void Visit(Category c) => _cat.Add(c);

        public void Visit(Operation o) => _ops.Add(o);

        public string End() => JsonSerializer.Serialize(new{accounts=_acc,categories=_cat,operations=_ops}, new JsonSerializerOptions{WriteIndented=true});
    }
}