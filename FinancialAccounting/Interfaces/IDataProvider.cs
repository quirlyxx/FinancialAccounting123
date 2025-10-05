using FinancialAccounting.Models;

namespace FinancialAccounting.Interfaces
{
    public interface IDataProvider
    {
        string FilePath { get; set; }
        public void SaveData(Finance finance);
        public void SaveData(List<Finance> finances);
        public List<Finance>? LoadData(bool type);
        public void Delete(Guid? Id);
    }
}
