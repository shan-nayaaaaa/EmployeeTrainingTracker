using Microsoft.Data.SqlClient;

namespace TrainingTrackerDataLayer.Sql
{
    // The ONLY place that knows how to reach SQL Server.
    public class DbConnection
    {
        private readonly string _connectionString;

        public DbConnection(string? connectionString = null)
        {
            _connectionString = connectionString ?? DefaultConnectionString;
        }

        // (localdb)\MSSQLLocalDB comes with Visual Studio. If you use SQL Server Express,
        // change it to  .\SQLEXPRESS  (see the steps in the chat).
        public const string DefaultConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=EmployeeTrainingTrackerDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public SqlConnection Open()
        {
            var conn = new SqlConnection(_connectionString);
            conn.Open();
            return conn;
        }
    }
}
