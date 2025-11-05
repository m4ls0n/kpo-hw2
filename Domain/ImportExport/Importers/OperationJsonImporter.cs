using System.Text.Json;

namespace FinancePatternsApp.Domain.ImportExport.Importers
{
    /// <summary>импорт операций из JSON-массива DTO</summary>
    public sealed class OperationJsonImporter : OperationImporterTemplate
    {
        /// <summary>конструктор</summary>
        public OperationJsonImporter(FinancePatternsApp.Domain.Services.FinanceFacade f) : base(f) {}

        protected override IEnumerable<Dto> Parse(string raw) => JsonSerializer.Deserialize<List<Dto>>(raw) ?? new();
    }
}