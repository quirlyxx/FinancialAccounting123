
using FinancialAccounting.DAL;
using FinancialAccounting.Interfaces;
using FinancialAccounting.Models;

namespace FinancialAccounting.BLL
{
    public class Report
    {
        public readonly IDataProvider saveLoadData;
        public Report(IDataProvider saveLoadData)
        {
            this.saveLoadData = saveLoadData;
        }
        public decimal Amount(bool Type)
        {
            List<Finance> finances = saveLoadData.LoadData(Type);
            decimal totalAmount = finances.Sum(x => x.Amount);
            return totalAmount;
        }

        public decimal Amount(bool Type, DateTime startDate, DateTime endDate)
        {
            List<Finance> finances = saveLoadData.LoadData(Type);
            finances = finances.Where(x => x.Date >= startDate && x.Date <= endDate).ToList();
            decimal Amount = finances.Sum(x => x.Amount);
            return Amount;
        }
        public List<Finance>? GetFinancesGroupByMounth(bool Type)
        {
            List<Finance>? finances = saveLoadData.LoadData(Type);
            var groupedFinances = finances
                .GroupBy(f => new { f.Date.Year, f.Date.Month })
                .Select(g => new Finance
                {
                    Id = Guid.NewGuid(),
                    Description = $"{g.Key.Year}-{g.Key.Month}",
                    Amount = g.Sum(f => f.Amount),
                    Date = new DateTime(g.Key.Year, g.Key.Month, 1),
                    Type = Type
                })
                .OrderByDescending(f => f.Date)
                .ToList();
            return groupedFinances;
        }
    }
}
