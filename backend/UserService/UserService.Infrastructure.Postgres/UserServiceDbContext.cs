using Microsoft.EntityFrameworkCore;
using UserService.Core.Repositories;
using UserService.Domain;

namespace UserService.Infrastructure.Postgres;

public class UserServiceDbContext(DbContextOptions<UserServiceDbContext> options) : DbContext(options), IUserReadDbContext
{
    public DbSet<Tree> Trees => Set<Tree>();
    public IQueryable<Tree> TreesQuery => Trees.AsNoTracking().AsQueryable();

    public DbSet<Journal> Journals => Set<Journal>();
    public IQueryable<Journal> JournalsQuery => Journals.AsNoTracking().AsQueryable();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(UserServiceDbContext).Assembly);
    }
}