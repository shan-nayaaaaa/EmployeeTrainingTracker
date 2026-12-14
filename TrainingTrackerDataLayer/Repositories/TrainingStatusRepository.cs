using TrainingTrackerDataLayer.Interfaces;
using TrainingTrackerDataLayer.Models;

namespace TrainingTrackerDataLayer.Repositories
{
    public class TrainingStatusRepository : InMemoryRepository<TrainingStatus>, ITrainingStatusRepository
    {
        protected override void SetId(TrainingStatus entity, int id) => entity.Id = id;
        protected override int GetId(TrainingStatus entity) => entity.Id;

        public TrainingStatus? GetByTraineeAndTraining(int traineeId, int trainingId) =>
            Items.FirstOrDefault(s => s.TraineeId == traineeId && s.TrainingId == trainingId);

        public int RemoveByTraineeId(int traineeId) => Items.RemoveAll(s => s.TraineeId == traineeId);

        public int RemoveByTrainingId(int trainingId) => Items.RemoveAll(s => s.TrainingId == trainingId);
    }
}
