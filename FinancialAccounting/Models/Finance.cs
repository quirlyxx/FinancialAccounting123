
namespace FinancialAccounting.Models
{
    public class Finance
    {
        public Guid Id { get; set; }
        public string? Description { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public bool Type { get; set; } 
        public Finance()
        {
            
        }
        public Finance(Guid id, string? description, decimal amount, DateTime date, bool type)
        {
            Id = id;
            Description = description;
            Amount = amount;
            Date = date;
            Type = type;
        }
    }
}
