using TrainingTrackerDataLayer.Interfaces;

namespace TrainingTrackerDataLayer.Repositories
{
    // Stores items in a List<T> and hands out ids (1, 2, 3...).
    public abstract class InMemoryRepository<T> : IRepository<T>
    {
        protected readonly List<T> Items = new();
        private int _nextId = 1;

        protected abstract void SetId(T entity, int id);
        protected abstract int GetId(T entity);

        public T Add(T entity)
        {
            SetId(entity, _nextId++);
            Items.Add(entity);
            return entity;
        }

        public IReadOnlyList<T> GetAll() => Items.AsReadOnly();

        public T? GetById(int id) => Items.FirstOrDefault(i => GetId(i) == id);

        public bool Remove(int id)
        {
            T? item = GetById(id);
            return item != null && Items.Remove(item);
        }

        public void ReplaceAll(IEnumerable<T> items)
        {
            Items.Clear();
            Items.AddRange(items);
            _nextId = Items.Count == 0 ? 1 : Items.Max(i => GetId(i)) + 1;
        }
    }
}
