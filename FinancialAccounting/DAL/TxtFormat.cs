using FinancialAccounting.Interfaces;
using FinancialAccounting.Models;

namespace FinancialAccounting.DAL
{
    public class TxtFormat : IDataProvider
    {
        private string _filePath = "";
        public string FilePath
        {
            get
            {
                return _filePath;
            }
            set
            {
                if (!File.Exists(value))
                {
                    File.Create(value).Close();
                    _filePath = value;
                }
                else
                {
                    _filePath = value;
                }
            }
        }

        public TxtFormat(string? filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                FilePath = "finances.txt";
            }
            else
            {
                FilePath = filePath;
            }
        }

        // Format: Id|Description|Amount|Date|Type
        private string FinanceToLine(Finance finance)
        {
            return $"{finance.Id}|{finance.Description}|{finance.Amount}|{finance.Date:O}|{finance.Type}";
        }

        private Finance? LineToFinance(string line)
        {
            var parts = line.Split('|');
            if (parts.Length != 5) return null;
            try
            {
                return new Finance
                {
                    Id = Guid.Parse(parts[0]),
                    Description = parts[1],
                    Amount = decimal.Parse(parts[2]),
                    Date = DateTime.Parse(parts[3], null, System.Globalization.DateTimeStyles.RoundtripKind),
                    Type = bool.Parse(parts[4])
                };
            }
            catch
            {
                return null;
            }
        }

        public void SaveData(Finance finance)
        {
            File.AppendAllText(FilePath, FinanceToLine(finance) + Environment.NewLine);
        }

        public void SaveData(List<Finance> finances)
        {
            var lines = finances.Select(FinanceToLine);
            File.AppendAllLines(FilePath, lines);
        }

        public List<Finance>? LoadData(bool type)
        {
            if (!File.Exists(FilePath))
                return null;

            var lines = File.ReadAllLines(FilePath);
            var finances = lines.Select(LineToFinance)
                                .Where(f => f != null && f.Type == type)
                                .OrderByDescending(f => f.Date)
                                .ToList();

            return finances.Count > 0 ? finances! : null;
        }

        public void Delete(Guid? Id)
        {
            if (!File.Exists(FilePath))
                return;

            var lines = File.ReadAllLines(FilePath);
            var finances = lines.Select(LineToFinance)
                                .Where(f => f != null)
                                .ToList();

            var financeToRemove = finances.FirstOrDefault(f => f.Id == Id);
            if (financeToRemove == null)
                return;

            finances.Remove(financeToRemove);

            var updatedLines = finances.Select(FinanceToLine);
            File.WriteAllLines(FilePath, updatedLines);
        }
    }
}