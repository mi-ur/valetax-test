using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using UserService.Contracts.Tree;
using UserService.Core.Repositories;
using DomainTree = UserService.Domain.Tree;

namespace UserService.Core.Features.Tree;

public class GetTreeByName
{
    public sealed class GetEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("user.tree.get", async Task<TreeResponse> ([FromQuery] string treeName,
                [FromServices] GetTreeHandler handler,
                CancellationToken ct) => await handler.Handle(treeName, ct))
                .RequireAuthorization();
        }
    }
}

public sealed class GetTreeHandler(ITreeRepository treeRepository)
{
    public async Task<TreeResponse> Handle(string treeName, CancellationToken ct)
    {
        var tree = await treeRepository.GetTreeByNameAsync(treeName, ct);

        if (tree is null)
        {
            tree = DomainTree.Create(treeName);
            await treeRepository.AddTreeAsync(tree, ct);
        }

        var nodeMap = tree.Nodes.ToDictionary(n => n.Id,
            n => new TreeResponse(n.Id, n.Name!, []));

        var roots = new List<TreeResponse>();

        foreach (var node in tree.Nodes)
            if (node.ParentNodeId is null)
                roots.Add(nodeMap[node.Id]);
            else if (nodeMap.TryGetValue(node.ParentNodeId.Value, out var parent))
                parent.Children.Add(nodeMap[node.Id]);

        return new TreeResponse(tree.Id, tree.Name, roots);
    }
}