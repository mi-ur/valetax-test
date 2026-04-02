namespace UserService.Domain;

public class Tree
{
    protected Tree()
    {
    }

    protected Tree(Guid id, string name)
    {
        Id = id;
        Name = name;
    }

    public Guid Id { get; protected set; }
    public string Name { get; protected set; }

    public ICollection<Node> Nodes { get; protected set; } = [];

    public static Tree Create(string name)
    {
        return new Tree(Guid.NewGuid(), name);
    }
}