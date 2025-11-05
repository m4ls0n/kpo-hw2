namespace FinancePatternsApp.Domain.ImportExport.Importers
{
    /// <summary>импорт операций из CSV (одна операция в строке)</summary>
    public sealed class OperationCsvImporter : OperationImporterTemplate
    {
        /// <summary>конструктор</summary>
        public OperationCsvImporter(FinancePatternsApp.Domain.Services.FinanceFacade f) : base(f) {}

        protected override IEnumerable<Dto> Parse(string raw)
        {
            foreach(var line in raw.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (line.StartsWith("#"))
                {
                    continue;
                }
                var p = line.Split(',');
                if (p.Length < 5)
                {
                    continue;
                }
                yield return new Dto(Guid.Parse(p[0]), Guid.Parse(p[1]), Enum.Parse<FinancePatternsApp.Domain.Enums.FlowType>(p[2], true), decimal.Parse(p[3]), DateOnly.Parse(p[4]), p.Length>5 ? string.Join(",", p, 5, p.Length-5) : null);
            }
        }
    }
}