using TrainingTrackerDataLayer.Models;

namespace TrainingTrackerDataLayer.Interfaces
{
    public interface ITraineeRepository : IRepository<Trainee>
    {
        Trainee? GetByName(string name);
    }
}
