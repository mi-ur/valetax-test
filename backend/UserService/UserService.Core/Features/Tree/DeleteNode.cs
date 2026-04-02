using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using UserService.Core.Exceptions;
using UserService.Core.Repositories;

namespace UserService.Core.Features.Tree;

public class DeleteNode
{
    public sealed class DeleteEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("user.tree.node.delete", async ([FromQuery] Guid nodeId,
                [FromServices] DeleteNodeHandler handler,
                CancellationToken ct) => await handler.Handle(nodeId, ct))
                .RequireAuthorization();
        }
    }
}

public sealed class DeleteNodeHandler(ITreeRepository treeRepository)
{
    public async Task<IResult> Handle(Guid nodeId, CancellationToken ct)
    {
        var tree = await treeRepository.GetByNodeIdAsync(nodeId, ct);
        if (tree is null)
            return Results.NotFound($"Node '{nodeId}' not found.");

        var node = tree.Nodes.First(n => n.Id == nodeId);

        if (tree.Nodes.Any(n => n.ParentNodeId == nodeId))
            throw new SecureException("You have to delete all children nodes first");

        tree.Nodes.Remove(node);
        await treeRepository.UpdateAsync(ct);

        return Results.Ok();
    }
}