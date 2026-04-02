namespace UserService.Contracts.Journal;

public record JournalFilterRequest(DateTime? From, DateTime? To, string Search);
