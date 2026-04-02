using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using UserService.Contracts.Tree;
using UserService.Core.Repositories;
using UserService.Domain;

namespace UserService.Core.Features.Tree;

public class CreateNode
{
    public sealed class CreateEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("user.tree.node.create", async ([AsParameters] CreateNodeRequest request,
                [FromServices] CreateNodeHandler handler,
                CancellationToken ct) => await handler.Handle(request, ct))
                .RequireAuthorization();
        }
    }
}

public sealed class CreateNodeHandler(ITreeRepository treeRepository)
{
    public async Task<IResult> Handle(CreateNodeRequest request, CancellationToken ct)
    {
        var tree = await treeRepository.GetTreeByNameAsync(request.TreeName, ct);
        if (tree is null)
            return Results.NotFound($"Tree '{request.TreeName}' not found.");

        if (request.ParentNodeId is not null)
        {
            var parentNode = tree.Nodes.FirstOrDefault(n => n.Id == request.ParentNodeId);
            if (parentNode is null)
                return Results.BadRequest("Parent node not found or does not belong to the tree.");

            var siblingExists = tree.Nodes
                .Any(n => n.ParentNodeId == request.ParentNodeId && n.Name == request.NodeName);
            if (siblingExists)
                return Results.Conflict($"Node '{request.NodeName}' already exists among siblings.");
        }
        else
        {
            var rootExists = tree.Nodes
                .Any(n => n.ParentNodeId is null && n.Name == request.NodeName);
            if (rootExists)
                return Results.Conflict($"Node '{request.NodeName}' already exists at the first level.");
        }

        var node = Node.Create(tree.Id, request.ParentNodeId, request.NodeName);
        await treeRepository.AddNodeAsync(node, ct);

        return Results.Ok();
    }
}