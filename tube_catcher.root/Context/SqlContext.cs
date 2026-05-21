using Microsoft.EntityFrameworkCore;
using tube_catcher.core.Entities;

namespace tube_catcher.root.Context
{
    public sealed class SqlContext : DbContext
    {
        public SqlContext(DbContextOptions<SqlContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasQueryFilter(x => x.DateDeleted == null);

            base.OnModelCreating(modelBuilder);
        }
    }
}
