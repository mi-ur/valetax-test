namespace UserService.Contracts.Journal;

public record JournalResponse(Guid Id, Guid EventId, DateTime CreatedAt, string Text);