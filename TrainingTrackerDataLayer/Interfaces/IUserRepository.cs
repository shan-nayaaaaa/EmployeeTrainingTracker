using TrainingTrackerDataLayer.Models;

namespace TrainingTrackerDataLayer.Interfaces
{
    public interface IUserRepository
    {
        User? GetByUsername(string username);
        int Count();
        void Add(User user);
    }
}
