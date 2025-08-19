using NewApiProject.Models;
using System.Collections.Concurrent;
using System.Linq.Expressions;

namespace NewApiProject.Repositories
{
    /// <summary>
    /// In-memory repository implementation providing common data access operations
    /// </summary>
    /// <typeparam name="T">Entity type that inherits from BaseEntity</typeparam>
    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
        private readonly ConcurrentDictionary<int, T> _data;
        private int _nextId = 1;

        public Repository()
        {
            _data = new ConcurrentDictionary<int, T>();
        }

        public virtual Task<T?> GetByIdAsync(int id)
        {
            _data.TryGetValue(id, out var entity);
            return Task.FromResult(entity);
        }

        public virtual Task<IEnumerable<T>> GetAllAsync()
        {
            return Task.FromResult(_data.Values.AsEnumerable());
        }

        public virtual Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            var compiled = predicate.Compile();
            var results = _data.Values.Where(compiled);
            return Task.FromResult(results);
        }

        public virtual Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
        {
            var compiled = predicate.Compile();
            var result = _data.Values.FirstOrDefault(compiled);
            return Task.FromResult(result);
        }

        public virtual Task<T> AddAsync(T entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            entity.Id = _nextId++;
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;

            _data.TryAdd(entity.Id, entity);
            return Task.FromResult(entity);
        }

        public virtual Task<T> UpdateAsync(T entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            if (!_data.ContainsKey(entity.Id))
                throw new KeyNotFoundException($"Entity with ID {entity.Id} not found");

            entity.UpdatedAt = DateTime.UtcNow;
            _data[entity.Id] = entity;
            return Task.FromResult(entity);
        }

        public virtual Task<bool> DeleteAsync(int id)
        {
            var removed = _data.TryRemove(id, out _);
            return Task.FromResult(removed);
        }

        public virtual Task<bool> ExistsAsync(int id)
        {
            var exists = _data.ContainsKey(id);
            return Task.FromResult(exists);
        }

        public virtual Task<int> CountAsync()
        {
            return Task.FromResult(_data.Count);
        }

        public virtual Task<int> CountAsync(Expression<Func<T, bool>> predicate)
        {
            var compiled = predicate.Compile();
            var count = _data.Values.Count(compiled);
            return Task.FromResult(count);
        }

        // Protected method to access the data for derived classes
        protected ConcurrentDictionary<int, T> GetData() => _data;
        
        // Protected method to set next ID for seeding
        protected void SetNextId(int nextId) => _nextId = nextId;
    }
}
