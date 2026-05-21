using tube_catcher.core.Entities;

namespace tube_catcher.core.Interfaces.Repositories
{
    public interface IBaseRepository<T> where T : BaseEntity
    {
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        Task<T> GetValueAsync(Guid id, CancellationToken cancellationToken);
        Task<IEnumerable<T>> GetValuesAsync(CancellationToken cancellationToken);
    }
}
