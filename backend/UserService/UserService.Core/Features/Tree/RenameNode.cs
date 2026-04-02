using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using UserService.Contracts.Tree;
using UserService.Core.Repositories;

namespace UserService.Core.Features.Tree;

public class RenameNode
{
    public sealed class RenameEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("user.tree.node.rename", async ([AsParameters] RenameNodeRequest request,
                [FromServices] RenameNodeHandler handler,
                CancellationToken ct) => await handler.Handle(request, ct))
                .RequireAuthorization();
        }
    }
}

public sealed class RenameNodeHandler(ITreeRepository treeRepository)
{
    public async Task<IResult> Handle(RenameNodeRequest request, CancellationToken ct)
    {
        var tree = await treeRepository.GetByNodeIdAsync(request.NodeId, ct);
        if (tree is null)
            return Results.NotFound($"Node '{request.NodeId}' not found.");

        var node = tree.Nodes.First(n => n.Id == request.NodeId);

        if (node.Name == request.NewNodeName)
            return Results.Ok();

        var siblingExists = tree.Nodes
            .Any(n => n.ParentNodeId == node.ParentNodeId && n.Id != node.Id && n.Name == request.NewNodeName);
        if (siblingExists)
            return Results.Conflict($"Node '{request.NewNodeName}' already exists among siblings.");

        node.Rename(request.NewNodeName);
        await treeRepository.UpdateAsync(ct);

        return Results.Ok();
    }
}