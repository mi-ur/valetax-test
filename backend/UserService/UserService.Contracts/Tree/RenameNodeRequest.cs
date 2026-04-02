using Microsoft.AspNetCore.Mvc;

namespace UserService.Contracts.Tree;

public record RenameNodeRequest(
    [FromQuery] Guid NodeId,
    [FromQuery] string NewNodeName);