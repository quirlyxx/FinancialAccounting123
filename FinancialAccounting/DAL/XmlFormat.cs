using System.Xml.Serialization;
using FinancialAccounting.Interfaces;
using FinancialAccounting.Models;

namespace FinancialAccounting.DAL
{
    public class XmlFormat : IDataProvider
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

        private XmlSerializer Serializer => new XmlSerializer(typeof(List<Finance>));

        public XmlFormat(string? filePath)
        {
            if (String.IsNullOrEmpty(filePath))
            {
                FilePath = "finances.xml";
            }
            else
            {
                FilePath = filePath;
            }
        }

        private List<Finance>? ReadAllNullable()
        {
            if (!File.Exists(FilePath))
            {
                return null;
            }

            string content = File.ReadAllText(FilePath);
            if (String.IsNullOrWhiteSpace(content))
            {
                return null;
            }

            try
            {
                using StringReader sr = new StringReader(content);
                return (List<Finance>?)Serializer.Deserialize(sr);
            }
            catch
            {
                return null;
            }
        }

        private void WriteAll(List<Finance> finances)
        {
            using FileStream fs = new FileStream(FilePath, FileMode.Create, FileAccess.Write);
            Serializer.Serialize(fs, finances);
        }

        public void SaveData(Finance finance)
        {
            List<Finance> finances = ReadAllNullable() ?? new List<Finance>();
            finances.Add(finance);
            WriteAll(finances);
        }

        public void SaveData(List<Finance> finances)
        {
            List<Finance> existFinances = ReadAllNullable() ?? new List<Finance>();
            existFinances.AddRange(finances);
            WriteAll(existFinances);
        }

        public List<Finance>? LoadData(bool type)
        {
            List<Finance>? finances = ReadAllNullable();
            if (finances == null)
            {
                return null;
            }

            List<Finance> filteredFinances = finances.Where(f => f.Type == type)
                                                     .OrderByDescending(f => f.Date)
                                                     .ToList();
            return filteredFinances;
        }

        public void Delete(Guid? Id)
        {
            List<Finance>? finances = ReadAllNullable();
            if (finances == null || finances.Count == 0)
            {
                return;
            }

            Finance? financeToRemove = finances.FirstOrDefault(f => f.Id == Id);
            if (financeToRemove == null)
            {
                return;
            }

            finances.Remove(financeToRemove);

            if (finances.Count == 0)
            {
                if (File.Exists(FilePath))
                {
                    File.Delete(FilePath);
                    File.Create(FilePath).Close();
                }
            }
            else
            {
                WriteAll(finances);
            }
        }
    }
}
