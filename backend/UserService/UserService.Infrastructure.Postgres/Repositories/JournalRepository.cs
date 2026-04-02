using Microsoft.EntityFrameworkCore;
using UserService.Core.Repositories;
using UserService.Domain;

namespace UserService.Infrastructure.Postgres.Repositories;

internal class JournalRepository(UserServiceDbContext db) : IJournalRepository
{
    public async Task AddAsync(Journal journal, CancellationToken ct = default)
    {
        await db.Journals.AddAsync(journal, ct);
        await db.SaveChangesAsync(ct);
    }

    public Task<Journal?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => db.Journals.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
}
