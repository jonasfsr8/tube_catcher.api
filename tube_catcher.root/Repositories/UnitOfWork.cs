using tube_catcher.core.Interfaces.Repositories;
using tube_catcher.root.Context;

namespace tube_catcher.root.Repositories
{
    public sealed class UnitOfWork : IUnitOfWork
    {
        private readonly SqlContext _context;

        public UnitOfWork(SqlContext context)
        {
            _context = context;
        }

        public async Task CommitAsync(CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
