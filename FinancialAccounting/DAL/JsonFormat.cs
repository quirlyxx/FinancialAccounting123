using System.Text.Json;
using FinancialAccounting.Interfaces;
using FinancialAccounting.Models;

namespace FinancialAccounting.DAL
{
    public class JsonFormat : IDataProvider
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
        public JsonFormat(string? filePath)
        {
            if (String.IsNullOrEmpty(filePath))
            {
                FilePath = "finances.json";
            }
            else
            {
                FilePath = filePath;
            }
        }
        public void SaveData(Finance finance)
        {
            List<Finance> finances = new List<Finance>();
            string json = File.ReadAllText(FilePath);
            var options = new JsonSerializerOptions { WriteIndented = true };
            if (String.IsNullOrEmpty(json))
            {
                finances.Add(finance);
                string updatedJson = JsonSerializer.Serialize(finances, options);
                File.WriteAllText(FilePath, updatedJson);
            }
            else
            { 
                finances = JsonSerializer.Deserialize<List<Finance>>(json) ?? new List<Finance>();
                finances.Add(finance);
                string updatedJson = JsonSerializer.Serialize(finances, options);
                File.WriteAllText(FilePath, updatedJson);
            }
        }
        public void SaveData(List<Finance> finances)
        {
            List<Finance> existFinances = new List<Finance>();
            string json = File.ReadAllText(FilePath);
            var options = new JsonSerializerOptions { WriteIndented = true };
            if (String.IsNullOrEmpty(json))
            {
                existFinances.AddRange(finances);
                string updatedJson = JsonSerializer.Serialize(finances, options);
                File.WriteAllText(FilePath, updatedJson);
            }
            else
            { 
                existFinances = JsonSerializer.Deserialize<List<Finance>>(json) ?? new List<Finance>();
                finances.AddRange(finances);
                string updatedJson = JsonSerializer.Serialize(finances, options);
                File.WriteAllText(FilePath, updatedJson);
            }
        }
        public List<Finance>? LoadData(bool type)
        {
            string json = File.ReadAllText(FilePath);
            if (String.IsNullOrEmpty(json))
            {
                return null;
            }
            List<Finance>? finances = JsonSerializer.Deserialize<List<Finance>>(json);
            if (finances == null) 
            { 
                return null;
            }
            List<Finance> filteredFinances = new List<Finance>();
            foreach (var item in finances)
            { 
                if(item.Type == type) filteredFinances.Add(item);
            }
            filteredFinances = filteredFinances.OrderByDescending(f => f.Date).ToList();
            return filteredFinances;
        }
        public void Delete(Guid? Id)
        {
            List<Finance>? finances = LoadData(true);
            finances?.AddRange(LoadData(false) ?? new List<Finance>());
            if (finances == null || finances.Count == 0)
            {
                return;
            }
            Finance? finance = null;
            foreach (var item in finances)
            {
                if (item.Id == Id)
                {
                    finance = item;
                    break;
                }
            }
            if (finance == null)
            {
                return;
            }
            finances.Remove(finance);
            if (File.Exists(FilePath))
            { 
                File.Delete(FilePath);
                File.Create(FilePath).Close();
            }
            SaveData(finances);
        }
    }
}
