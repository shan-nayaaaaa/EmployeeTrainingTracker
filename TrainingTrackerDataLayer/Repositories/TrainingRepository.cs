using TrainingTrackerDataLayer.Interfaces;
using TrainingTrackerDataLayer.Models;

namespace TrainingTrackerDataLayer.Repositories
{
    public class TrainingRepository : InMemoryRepository<Training>, ITrainingRepository
    {
        protected override void SetId(Training entity, int id) => entity.Id = id;
        protected override int GetId(Training entity) => entity.Id;

        public Training? GetByName(string name) =>
            Items.FirstOrDefault(t => t.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }
}
