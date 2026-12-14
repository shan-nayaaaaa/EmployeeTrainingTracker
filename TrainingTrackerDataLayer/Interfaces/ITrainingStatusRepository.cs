using TrainingTrackerDataLayer.Models;

namespace TrainingTrackerDataLayer.Interfaces
{
    public interface ITrainingStatusRepository : IRepository<TrainingStatus>
    {
        TrainingStatus? GetByTraineeAndTraining(int traineeId, int trainingId);
        int RemoveByTraineeId(int traineeId);
        int RemoveByTrainingId(int trainingId);
    }
}
