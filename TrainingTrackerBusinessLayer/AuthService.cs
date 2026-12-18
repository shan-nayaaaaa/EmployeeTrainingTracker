using System.Security.Cryptography;
using TrainingTrackerDataLayer.Interfaces;
using TrainingTrackerDataLayer.Models;

namespace TrainingTrackerBusinessLayer
{
    public class AuthService
    {
        private const string DefaultUsername = "admin";
        private const string DefaultPassword = "1234";
        private const int Iterations = 100_000;

        private readonly IUserRepository _users;

        public AuthService(IUserRepository users)
        {
            _users = users;

            // First run: create the default admin account.
            if (_users.Count() == 0)
                _users.Add(CreateUser(DefaultUsername, DefaultPassword));
        }

        public bool Login(string? username, string? password)
        {
            username = username?.Trim();
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                return false;

            User? user = _users.GetByUsername(username);
            if (user == null) return false;

            byte[] expected = Convert.FromBase64String(user.PasswordHash);
            byte[] actual = Hash(password, Convert.FromBase64String(user.Salt));
            return CryptographicOperations.FixedTimeEquals(expected, actual);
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