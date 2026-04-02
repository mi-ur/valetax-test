using Microsoft.EntityFrameworkCore;
using UserService.Core.Repositories;
using UserService.Domain;

namespace UserService.Infrastructure.Postgres.Repositories;

internal class TreeRepository(UserServiceDbContext db) : ITreeRepository
{
    public Task<Tree?> GetTreeByNameAsync(string name, CancellationToken ct = default)
    {
        return db.Trees.Include(x => x.Nodes).FirstOrDefaultAsync(x => x.Name == name, ct);
    }

    public Task<Tree?> GetByNodeIdAsync(Guid nodeId, CancellationToken ct = default)
    {
        return db.Trees.Include(x => x.Nodes).FirstOrDefaultAsync(x => x.Nodes.Any(n => n.Id == nodeId), ct);
    }

    public async Task AddTreeAsync(Tree tree, CancellationToken ct = default)
    {
        await db.Trees.AddAsync(tree, ct);
        await db.SaveChangesAsync(ct);
    }

    public async Task AddNodeAsync(Node node, CancellationToken ct = default)
    {
        await db.Set<Node>().AddAsync(node, ct);
        await db.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(CancellationToken ct = default)
    {
        return db.SaveChangesAsync(ct);
    }
}