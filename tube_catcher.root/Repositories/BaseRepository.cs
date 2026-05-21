using Microsoft.EntityFrameworkCore;
using tube_catcher.core.Entities;
using tube_catcher.core.Interfaces.Repositories;
using tube_catcher.root.Context;

namespace tube_catcher.root.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
    {
        private readonly SqlContext _context;

        public BaseRepository(SqlContext context)
        {
            _context = context;
        }

        public void Add(T entity)
        {
            entity.DateCreated = DateTimeOffset.UtcNow;
            _context.Add(entity);
        }

        public void Update(T entity)
        {
            entity.DateUpdated = DateTimeOffset.UtcNow;
            _context.Update(entity);
        }

        public void Delete(T entity)
        {
            entity.DateDeleted = DateTimeOffset.UtcNow;
            _context.Update(entity);
        }

        public async Task<T> GetValueAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _context.Set<T>().FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        }

        public async Task<IEnumerable<T>> GetValuesAsync(CancellationToken cancellationToken)
        {
            return await _context.Set<T>().ToListAsync(cancellationToken);
        }
    }
}