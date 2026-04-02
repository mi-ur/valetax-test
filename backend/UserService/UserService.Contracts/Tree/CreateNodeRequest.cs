using Microsoft.AspNetCore.Mvc;

namespace UserService.Contracts.Tree;

public record CreateNodeRequest(
    [FromQuery] string TreeName,
    [FromQuery] string NodeName,
    [FromQuery] Guid? ParentNodeId);