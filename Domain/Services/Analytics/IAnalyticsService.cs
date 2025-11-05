namespace FinancePatternsApp.Domain.Services.Analytics
{
    /// <summary>краткая сводка по доходам/расходам</summary>
    public sealed record BalanceSummary(decimal Income, decimal Expense, decimal Net);

    /// <summary>интерфейс сервиса аналитики</summary>
    public interface IAnalyticsService
    {
        /// <summary>сводка по счёту за период</summary>
        BalanceSummary Summary(Guid accountId, DateOnly from, DateOnly to);

        /// <summary>группировка сумм по категориям</summary>
        IReadOnlyDictionary<Guid, decimal> GroupByCategory(Guid accountId, DateOnly from, DateOnly to, FinancePatternsApp.Domain.Enums.FlowType type);
    }
}