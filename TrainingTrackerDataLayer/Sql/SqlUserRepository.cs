using Microsoft.Data.SqlClient;
using TrainingTrackerDataLayer.Interfaces;
using TrainingTrackerDataLayer.Models;

namespace TrainingTrackerDataLayer.Sql
{
    public class SqlUserRepository : IUserRepository
    {
        private readonly DbConnection _db;
        public SqlUserRepository(DbConnection db) => _db = db;

        public User? GetByUsername(string username)
        {
            using var conn = _db.Open();
            using var cmd = new SqlCommand(
                "SELECT Username, Salt, PasswordHash FROM Users WHERE Username = @u", conn);
            cmd.Parameters.AddWithValue("@u", username);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return new User { Username = r.GetString(0), Salt = r.GetString(1), PasswordHash = r.GetString(2) };
        }

        public int Count()
        {
            using var conn = _db.Open();
            using var cmd = new SqlCommand("SELECT COUNT(*) FROM Users", conn);
            return (int)cmd.ExecuteScalar()!;
        }

        public void Add(User user)
        {
            using var conn = _db.Open();
            using var cmd = new SqlCommand(
                "INSERT INTO Users (Username, Salt, PasswordHash) VALUES (@u, @s, @h)", conn);
            cmd.Parameters.AddWithValue("@u", user.Username);
            cmd.Parameters.AddWithValue("@s", user.Salt);
            cmd.Parameters.AddWithValue("@h", user.PasswordHash);
            cmd.ExecuteNonQuery();
        }
    }
}
