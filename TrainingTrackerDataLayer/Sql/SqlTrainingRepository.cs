using Microsoft.Data.SqlClient;
using TrainingTrackerDataLayer.Interfaces;
using TrainingTrackerDataLayer.Models;

namespace TrainingTrackerDataLayer.Sql
{
    public class SqlTrainingRepository : ITrainingRepository
    {
        private readonly DbConnection _db;
        public SqlTrainingRepository(DbConnection db) => _db = db;

        public Training Add(Training entity)
        {
            using var conn = _db.Open();
            using var cmd = new SqlCommand(
                "INSERT INTO Trainings (Name, Date) OUTPUT INSERTED.Id VALUES (@name, @date)", conn);
            cmd.Parameters.AddWithValue("@name", entity.Name);
            cmd.Parameters.AddWithValue("@date", entity.Date.Date);
            entity.Id = (int)cmd.ExecuteScalar()!;
            return entity;
        }

        public IReadOnlyList<Training> GetAll()
        {
            var list = new List<Training>();
            using var conn = _db.Open();
            using var cmd = new SqlCommand("SELECT Id, Name, Date FROM Trainings ORDER BY Date", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(Map(r));
            return list;
        }

        public Training? GetById(int id)
        {
            using var conn = _db.Open();
            using var cmd = new SqlCommand("SELECT Id, Name, Date FROM Trainings WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public Training? GetByName(string name)
        {
            using var conn = _db.Open();
            using var cmd = new SqlCommand("SELECT Id, Name, Date FROM Trainings WHERE Name = @name", conn);
            cmd.Parameters.AddWithValue("@name", name);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public void Update(Training entity)
        {
            using var conn = _db.Open();
            using var cmd = new SqlCommand(
                "UPDATE Trainings SET Name = @name, Date = @date WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@name", entity.Name);
            cmd.Parameters.AddWithValue("@date", entity.Date.Date);
            cmd.Parameters.AddWithValue("@id", entity.Id);
            cmd.ExecuteNonQuery();
        }

        public bool Remove(int id)
        {
            using var conn = _db.Open();
            using var cmd = new SqlCommand("DELETE FROM Trainings WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        private static Training Map(SqlDataReader r) => new()
        {
            Id = r.GetInt32(0),
            Name = r.GetString(1),
            Date = r.GetDateTime(2)
        };
    }
}
