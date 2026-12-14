using TrainingTrackerDataLayer.Models;

namespace TrainingTrackerDataLayer.Interfaces
{
    public interface ITrainingRepository : IRepository<Training>
    {
        Training? GetByName(string name);
    }
}
