using FinancialAccounting.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAccounting.BLL
{
    //Клас з допоміжними методами
    public static class HelperApp
    {
        public static List<Finance> GetFinancesFromTable(DataGridView dgv, bool type, string idCol, string descCol, string amountCol, string dateCol)
        {
            var finances = new List<Finance>();
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;
                try
                {
                    var idStr = row.Cells[idCol].Value?.ToString();
                    var desc = row.Cells[descCol].Value?.ToString();
                    var amountStr = row.Cells[amountCol].Value?.ToString();
                    var dateStr = row.Cells[dateCol].Value?.ToString();

                    if (string.IsNullOrWhiteSpace(idStr) || string.IsNullOrWhiteSpace(amountStr) || string.IsNullOrWhiteSpace(dateStr))
                        continue;

                    var finance = new Finance
                    {
                        Id = Guid.Parse(idStr),
                        Description = desc,
                        Amount = decimal.Parse(amountStr),
                        Date = DateTime.Parse(dateStr),
                        Type = type
                    };
                    finances.Add(finance);
                }
                catch
                {
                    continue;
                }
            }
            return finances;
        }
        public static void ClearFile(string path)
        {
            if (!File.Exists(path))
            {
                return;
            }
            File.Delete(path);
            File.Create(path).Close();
        }
    }
}
