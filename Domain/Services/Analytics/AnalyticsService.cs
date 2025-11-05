using FinancePatternsApp.Domain.Enums;
using FinancePatternsApp.Domain.Repositories;

namespace FinancePatternsApp.Domain.Services.Analytics
{
    /// <summary>базовая реализация аналитики по операциям</summary>
    public sealed class AnalyticsService : IAnalyticsService
    {
        private readonly IOperationRepository _ops;

        /// <summary>конструктор</summary>
        public AnalyticsService(IOperationRepository ops) =>_ops = ops;

        public BalanceSummary Summary(Guid accountId, DateOnly from, DateOnly to)
        {
            decimal inc = 0;
            decimal exp = 0;
            foreach (var o in _ops.GetAll().Where(o => o.BankAccountId == accountId && o.Date >= from && o.Date <= to))
            {
                if (o.Type == FlowType.Income)
                {
                    inc += o.Amount;
                }
                else
                {
                    exp += o.Amount;
                }
            }
            return new BalanceSummary(inc, exp, inc - exp);
        }

        public IReadOnlyDictionary<Guid, decimal> GroupByCategory(Guid accountId, DateOnly from, DateOnly to, FlowType type) => _ops.GetAll().Where(o => o.BankAccountId == accountId && o.Type == type && o.Date >= from && o.Date <= to).GroupBy(o => o.CategoryId).ToDictionary(g => g.Key, g => g.Sum(o => o.Amount));
    }
}