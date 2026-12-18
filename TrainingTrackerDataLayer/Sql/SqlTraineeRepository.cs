using Microsoft.Data.SqlClient;
using TrainingTrackerDataLayer.Interfaces;
using TrainingTrackerDataLayer.Models;

namespace TrainingTrackerDataLayer.Sql
{
    public class SqlTraineeRepository : ITraineeRepository
    {
        private readonly DbConnection _db;
        public SqlTraineeRepository(DbConnection db) => _db = db;

        public Trainee Add(Trainee entity)
        {
            using var conn = _db.Open();
            using var cmd = new SqlCommand(
                "INSERT INTO Trainees (Name, Position) OUTPUT INSERTED.Id VALUES (@name, @position)", conn);
            cmd.Parameters.AddWithValue("@name", entity.Name);
            cmd.Parameters.AddWithValue("@position", entity.Position);
            entity.Id = (int)cmd.ExecuteScalar()!;
            return entity;
        }

        public IReadOnlyList<Trainee> GetAll()
        {
            var list = new List<Trainee>();
            using var conn = _db.Open();
            using var cmd = new SqlCommand("SELECT Id, Name, Position FROM Trainees ORDER BY Name", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(Map(r));
            return list;
        }

        public Trainee? GetById(int id)
        {
            using var conn = _db.Open();
            using var cmd = new SqlCommand("SELECT Id, Name, Position FROM Trainees WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public Trainee? GetByName(string name)
        {
            using var conn = _db.Open();
            using var cmd = new SqlCommand("SELECT Id, Name, Position FROM Trainees WHERE Name = @name", conn);
            cmd.Parameters.AddWithValue("@name", name);   // SQL Server compare is case-insensitive by default
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public void Update(Trainee entity)
        {
            using var conn = _db.Open();
            using var cmd = new SqlCommand(
                "UPDATE Trainees SET Name = @name, Position = @position WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@name", entity.Name);
            cmd.Parameters.AddWithValue("@position", entity.Position);
            cmd.Parameters.AddWithValue("@id", entity.Id);
            cmd.ExecuteNonQuery();
        }

        public bool Remove(int id)
        {
            using var conn = _db.Open();
            using var cmd = new SqlCommand("DELETE FROM Trainees WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;   // statuses are removed by ON DELETE CASCADE
        }

        private static Trainee Map(SqlDataReader r) => new()
        {
            Id = r.GetInt32(0),
            Name = r.GetString(1),
            Position = r.GetString(2)
        };
    }
}
