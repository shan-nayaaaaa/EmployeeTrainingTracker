using System.Security.Cryptography;
using System.Text.Json;
using TrainingTrackerDataLayer.Json;
using TrainingTrackerDataLayer.Models;

namespace TrainingTrackerBusinessLayer
{
    public class AuthService
    {
        private const string DefaultUsername = "admin";
        private const string DefaultPassword = "1234";
        private const int Iterations = 100_000;

        private readonly JsonUserStore _store;
        private List<User> _users = new();

        public AuthService(JsonUserStore store)
        {
            _store = store;
            LoadOrCreateUsers();
        }

        // Returns true when the username and password match a saved account.
        public bool Login(string? username, string? password)
        {
            username = username?.Trim();
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                return false;

            User? user = _users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
            if (user == null) return false;

            byte[] expected = Convert.FromBase64String(user.PasswordHash);
            byte[] actual = Hash(password, Convert.FromBase64String(user.Salt));
            return CryptographicOperations.FixedTimeEquals(expected, actual);
        }

        // First run (or unreadable file): create users.json with the default admin account.
        private void LoadOrCreateUsers()
        {
            try
            {
                if (_store.Exists())
                {
                    _users = _store.Load();
                    if (_users.Count > 0) return;
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                // fall through and recreate the default account
            }

            _users = new List<User> { CreateUser(DefaultUsername, DefaultPassword) };
            try
            {
                _store.Save(_users);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Could not write the file; the default account still works for this run.
            }
        }

        private static User CreateUser(string username, string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            return new User
            {
                Username = username,
                Salt = Convert.ToBase64String(salt),
                PasswordHash = Convert.ToBase64String(Hash(password, salt))
            };
        }

        private static byte[] Hash(string password, byte[] salt) =>
            Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
    }
}
