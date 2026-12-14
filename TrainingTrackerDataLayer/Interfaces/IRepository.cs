namespace TrainingTrackerDataLayer.Interfaces
{
    public interface IRepository<T>
    {
        T Add(T entity);
        IReadOnlyList<T> GetAll();
        T? GetById(int id);
        bool Remove(int id);

        // Replaces everything (used when a JSON file is opened).
        void ReplaceAll(IEnumerable<T> items);
    }
}
