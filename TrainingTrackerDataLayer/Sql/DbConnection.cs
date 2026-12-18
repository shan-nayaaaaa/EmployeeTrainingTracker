using Microsoft.Data.SqlClient;

namespace TrainingTrackerDataLayer.Sql
{
    // this only knows how to reach SQL Server.
    public class DbConnection
    {
        private readonly string _connectionString;

        public DbConnection(string? connectionString = null)
        {
            _connectionString = connectionString ?? DefaultConnectionString;
        }

        public const string DefaultConnectionString =
    @"Server=localhost\SQLEXPRESS;Database=EmployeeTrainingTrackerDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public SqlConnection Open()
        {
            var conn = new SqlConnection(_connectionString);
            conn.Open();
            return conn;
        }
    }
}
