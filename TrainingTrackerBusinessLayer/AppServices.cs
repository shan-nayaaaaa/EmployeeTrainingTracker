using TrainingTrackerDataLayer.Sql;

namespace TrainingTrackerBusinessLayer
{
    // Builds the services and connects them to the SQL Server repositories,
    // so the Forms never have to touch the Data Layer directly.
    public class AppServices
    {
        public TraineeService Trainees { get; }
        public TrainingService Trainings { get; }
        public TrainingStatusService Statuses { get; }
        public AuthService Auth { get; }

        public AppServices(string? connectionString = null)
        {
            var db = new DbConnection(connectionString);

            var traineeRepo = new SqlTraineeRepository(db);
            var trainingRepo = new SqlTrainingRepository(db);
            var statusRepo = new SqlTrainingStatusRepository(db);
            var userRepo = new SqlUserRepository(db);

            Trainees = new TraineeService(traineeRepo, statusRepo);
            Trainings = new TrainingService(trainingRepo, statusRepo);
            Statuses = new TrainingStatusService(traineeRepo, trainingRepo, statusRepo);
            Auth = new AuthService(userRepo);
        }
    }
}
