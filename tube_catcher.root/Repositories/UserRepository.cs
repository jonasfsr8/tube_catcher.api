using Microsoft.EntityFrameworkCore;
using tube_catcher.core.Entities;
using tube_catcher.core.Interfaces.Repositories;
using tube_catcher.root.Context;

namespace tube_catcher.root.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        private readonly SqlContext _context;

        public UserRepository(SqlContext context) : base(context)
        {
            _context = context;
        }

        public async Task<User> GetByEmailAsync(string email, CancellationToken cancellationToken)
        {
            return await _context.Set<User>().FirstOrDefaultAsync(t => t.Email == email, cancellationToken);
        }
    }
}
