using TrainingTrackerDataLayer.Interfaces;
using TrainingTrackerDataLayer.Models;

namespace TrainingTrackerDataLayer.Repositories
{
    public class TraineeRepository : InMemoryRepository<Trainee>, ITraineeRepository
    {
        protected override void SetId(Trainee entity, int id) => entity.Id = id;
        protected override int GetId(Trainee entity) => entity.Id;

        public Trainee? GetByName(string name) =>
            Items.FirstOrDefault(t => t.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }
}
