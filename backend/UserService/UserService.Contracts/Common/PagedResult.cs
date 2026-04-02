namespace UserService.Contracts.Common;

public record PagedResult<T>(int Skip, int Count, List<T> Items);