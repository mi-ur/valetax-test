namespace UserService.Domain;

public class Journal
{
    protected Journal()
    {
    }

    protected Journal(Guid id, Guid eventId, DateTime createdAt, string parameters, string stackTrace)
    {
        Id = id;
        EventId = eventId;
        CreatedAt = createdAt;
        Parameters = parameters;
        StackTrace = stackTrace;
    }

    public Guid Id { get; protected set; }
    public Guid EventId { get; protected set; }
    public DateTime CreatedAt { get; protected set; }
    public string Parameters { get; protected set; } = string.Empty;
    public string StackTrace { get; protected set; } = string.Empty;

    public static Journal Create(Guid eventId, string parameters, string stackTrace)
    {
        return new Journal(Guid.NewGuid(), eventId, DateTime.UtcNow, parameters, stackTrace);
    }
}
