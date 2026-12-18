using Microsoft.Data.SqlClient;
using TrainingTrackerDataLayer.Interfaces;
using TrainingTrackerDataLayer.Models;

namespace TrainingTrackerDataLayer.Sql
{
    public class SqlTrainingStatusRepository : ITrainingStatusRepository
    {
        private const string SelectColumns = "SELECT Id, TraineeId, TrainingId, Status FROM TrainingStatuses";

        private readonly DbConnection _db;
        public SqlTrainingStatusRepository(DbConnection db) => _db = db;

        public TrainingStatus Add(TrainingStatus entity)
        {
            using var conn = _db.Open();
            using var cmd = new SqlCommand(
                @"INSERT INTO TrainingStatuses (TraineeId, TrainingId, Status)
                  OUTPUT INSERTED.Id VALUES (@trainee, @training, @status)", conn);
            cmd.Parameters.AddWithValue("@trainee", entity.TraineeId);
            cmd.Parameters.AddWithValue("@training", entity.TrainingId);
            cmd.Parameters.AddWithValue("@status", (byte)entity.Status);
            entity.Id = (int)cmd.ExecuteScalar()!;
            return entity;
        }

        public IReadOnlyList<TrainingStatus> GetAll()
        {
            var list = new List<TrainingStatus>();
            using var conn = _db.Open();
            using var cmd = new SqlCommand(SelectColumns, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(Map(r));
            return list;
        }

        public TrainingStatus? GetById(int id)
        {
            using var conn = _db.Open();
            using var cmd = new SqlCommand(SelectColumns + " WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public TrainingStatus? GetByTraineeAndTraining(int traineeId, int trainingId)
        {
            using var conn = _db.Open();
            using var cmd = new SqlCommand(
                SelectColumns + " WHERE TraineeId = @trainee AND TrainingId = @training", conn);
            cmd.Parameters.AddWithValue("@trainee", traineeId);
            cmd.Parameters.AddWithValue("@training", trainingId);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public void Update(TrainingStatus entity)
        {
            using var conn = _db.Open();
            using var cmd = new SqlCommand(
                "UPDATE TrainingStatuses SET Status = @status WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@status", (byte)entity.Status);
            cmd.Parameters.AddWithValue("@id", entity.Id);
            cmd.ExecuteNonQuery();
        }

        public bool Remove(int id)
        {
            using var conn = _db.Open();
            using var cmd = new SqlCommand("DELETE FROM TrainingStatuses WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        // Kept so your existing services still compile. The database already does this
        // through ON DELETE CASCADE, so these normally find nothing left to delete.
        public int RemoveByTraineeId(int traineeId)
        {
            using var conn = _db.Open();
            using var cmd = new SqlCommand("DELETE FROM TrainingStatuses WHERE TraineeId = @id", conn);
            cmd.Parameters.AddWithValue("@id", traineeId);
            return cmd.ExecuteNonQuery();
        }

        public int RemoveByTrainingId(int trainingId)
        {
            using var conn = _db.Open();
            using var cmd = new SqlCommand("DELETE FROM TrainingStatuses WHERE TrainingId = @id", conn);
            cmd.Parameters.AddWithValue("@id", trainingId);
            return cmd.ExecuteNonQuery();
        }

        private static TrainingStatus Map(SqlDataReader r) => new()
        {
            Id = r.GetInt32(0),
            TraineeId = r.GetInt32(1),
            TrainingId = r.GetInt32(2),
            Status = (TrainingStatusType)r.GetByte(3)
        };
    }
}
