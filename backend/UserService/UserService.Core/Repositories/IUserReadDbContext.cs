using UserService.Domain;

namespace UserService.Core.Repositories;

public interface IUserReadDbContext
{
    IQueryable<Tree> TreesQuery { get; }
    IQueryable<Journal> JournalsQuery { get; }
}