namespace TrainingTrackerDataLayer.Interfaces
{
    public interface IRepository<T>
    {
        T Add(T entity);
        IReadOnlyList<T> GetAll();
        T? GetById(int id);
        void Update(T entity);     //saves changes to an existing row
        bool Remove(int id);
    }
}
