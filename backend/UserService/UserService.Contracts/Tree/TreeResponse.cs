namespace UserService.Contracts.Tree;

public record TreeResponse(Guid Id, string Name, List<TreeResponse> Children);