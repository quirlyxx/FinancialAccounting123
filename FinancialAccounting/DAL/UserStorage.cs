using FinancialAccounting.Interfaces;
using FinancialAccounting.Models;
using System.Text.Json;

namespace FinancialAccounting.DAL
{
    public class UserStorage : IUserProvider
    {
        public User? User { get; set; }
        private static readonly object _fileLock = new();
        private static readonly string _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "users.json");
        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true
        };

        public UserStorage(User user)
        {
            User = user;
        }
        public UserStorage()
        {
            
        }
        public void Delete(Guid Id)
        {
            lock (_fileLock)
            {
                var users = ReadUsersFromFile();
                var removed = users.RemoveAll(u => u.Id == Id);
                if (removed > 0)
                {
                    WriteUsersToFile(users);
                }
            }
        }

        public List<User> GetAllUsers()
        {
            lock (_fileLock)
            {
                return ReadUsersFromFile();
            }
        }

        public User GetUser(User user)
        {
            lock (_fileLock)
            {
                var users = ReadUsersFromFile();
                var stored = users.FirstOrDefault(u => string.Equals(u.Login, user.Login, StringComparison.OrdinalIgnoreCase));
                return stored!;
            }
        }

        public void Save()
        {
            if (User is null) throw new InvalidOperationException("User is null.");

            lock (_fileLock)
            {
                var users = ReadUsersFromFile();

                // Prevent duplicate logins
                if (users.Any(u => string.Equals(u.Login, User.Login, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new InvalidOperationException("A user with the same login already exists.");
                }

                if (User.Id == Guid.Empty)
                    User.Id = Guid.NewGuid();

                users.Add(User);
                WriteUsersToFile(users);
            }
        }

        public void Update(User user)
        {
            if (user is null) throw new ArgumentNullException(nameof(user));

            lock (_fileLock)
            {
                var users = ReadUsersFromFile();
                var idx = users.FindIndex(u => u.Id == user.Id);

                if (idx == -1)
                {
                    // Try match by login if Id wasn't set / found
                    idx = users.FindIndex(u => string.Equals(u.Login, user.Login, StringComparison.OrdinalIgnoreCase));
                }

                if (idx == -1)
                {
                    throw new InvalidOperationException("User to update was not found.");
                }

                // Ensure login uniqueness if changed
                var otherWithSameLogin = users.FirstOrDefault(u => u.Id != user.Id && string.Equals(u.Login, user.Login, StringComparison.OrdinalIgnoreCase));
                if (otherWithSameLogin != null)
                {
                    throw new InvalidOperationException("Another user with the same login already exists.");
                }

                users[idx].Login = user.Login;
                users[idx].PasswordHash = user.PasswordHash;
                // copy other properties if added later

                WriteUsersToFile(users);
            }
        }

        private static List<User> ReadUsersFromFile()
        {
            try
            {
                if (!File.Exists(_filePath))
                    return new List<User>();

                var json = File.ReadAllText(_filePath);
                if (string.IsNullOrWhiteSpace(json))
                    return new List<User>();

                var users = JsonSerializer.Deserialize<List<User>>(json, _jsonOptions);
                return users ?? new List<User>();
            }
            catch
            {
                // On read/deserialize errors, return empty list to avoid crashing the app. Caller may decide what to do.
                return new List<User>();
            }
        }

        private static void WriteUsersToFile(List<User> users)
        {
            var directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonSerializer.Serialize(users, _jsonOptions);
            File.WriteAllText(_filePath, json);
        }
    }
}
