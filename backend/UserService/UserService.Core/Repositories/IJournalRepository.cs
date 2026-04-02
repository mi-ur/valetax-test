using UserService.Domain;

namespace UserService.Core.Repositories;

public interface IJournalRepository
{
    Task AddAsync(Journal journal, CancellationToken ct = default);
    Task<Journal?> GetByIdAsync(Guid id, CancellationToken ct = default);
}
