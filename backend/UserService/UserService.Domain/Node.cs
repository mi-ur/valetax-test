namespace UserService.Domain;

public class Node
{
    protected Node()
    {
    }

    protected Node(Guid id, Guid treeId, Guid? parentNodeId, string name)
    {
        Id = id;
        TreeId = treeId;
        ParentNodeId = parentNodeId;
        Name = name;
    }

    public Guid Id { get; protected set; }
    public Guid TreeId { get; protected set; }
    public Guid? ParentNodeId { get; protected set; }
    public string? Name { get; protected set; }

    public Tree Tree { get; protected set; } = null!;
    public ICollection<Node> Children { get; protected set; } = [];

    public static Node Create(Guid treeId, Guid? parentNodeId, string name)
        => new(Guid.NewGuid(), treeId, parentNodeId, name);

    public void Rename(string newName) => Name = newName;
}
