using FinancialAccounting.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAccounting.Models
{
    public class User
    {
        public Guid Id { get; set; }
        public string Login { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public User()
        {
            
        }
        public User(Guid id, string login, string password)
        {
            Id = id;
            Login = login;
            PasswordHash = ComputeMd5(password);
        }
        public bool VerifyPassword(string password)
        {
            string hash = ComputeMd5(password);
            return hash.Equals(PasswordHash, StringComparison.OrdinalIgnoreCase);
        }
        public string ComputeMd5(string password)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(password);
                byte[] bytes = md5.ComputeHash(inputBytes);
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }
    }
}
