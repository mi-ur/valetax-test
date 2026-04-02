using UserService.Domain;

namespace UserService.Core.Repositories;

public interface ITreeRepository
{
    Task<Tree?> GetTreeByNameAsync(string name, CancellationToken ct = default);
    Task<Tree?> GetByNodeIdAsync(Guid nodeId, CancellationToken ct = default);
    Task AddTreeAsync(Tree tree, CancellationToken ct = default);
    Task AddNodeAsync(Node node, CancellationToken ct = default);
    Task UpdateAsync(CancellationToken ct = default);
}