namespace UserService.Contracts.Journal;

public record JournalInfoResponse(Guid Id, Guid EventId, DateTime CreatedAt);