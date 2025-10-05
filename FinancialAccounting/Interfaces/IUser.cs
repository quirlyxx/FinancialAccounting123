
using FinancialAccounting.Models;

namespace FinancialAccounting.Interfaces
{
    public interface IUserProvider
    {
        public User? User { get; set; }
        public void Save();
        public void Delete(Guid Id);
        public void Update(User user);
        public List<User> GetAllUsers();
        public User GetUser(User user);
    }
}
