using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using UserService.Contracts.Common;
using UserService.Contracts.Journal;
using UserService.Core.Repositories;

namespace UserService.Core.Features.Journal;

public class GetJournalRecordsRange
{
    public sealed class GetRangeEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("user.journal.getRange", async ([FromQuery] int skip,
                [FromQuery] int take,
                [FromBody] JournalFilterRequest? filter,
                [FromServices] GetJournalRecordsRangeHandler handler,
                CancellationToken ct) => await handler.Handle(skip, take, filter, ct))
                .RequireAuthorization();
        }
    }
}

public sealed class GetJournalRecordsRangeHandler(IUserReadDbContext db)
{
    public async Task<IResult> Handle(int skip, int take, JournalFilterRequest? filter, CancellationToken ct)
    {
        var query = db.JournalsQuery;

        if (filter is not null)
        {
            if (filter.From.HasValue)
                query = query.Where(x => x.CreatedAt >= filter.From.Value);

            if (filter.To.HasValue)
                query = query.Where(x => x.CreatedAt <= filter.To.Value);

            if (!string.IsNullOrEmpty(filter.Search))
                query = query.Where(x => x.StackTrace.Contains(filter.Search) ||
                                         x.Parameters.Contains(filter.Search));
        }

        var count = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip(skip)
            .Take(take)
            .Select(x => new JournalInfoResponse(x.Id, x.EventId, x.CreatedAt))
            .ToListAsync(ct);

        return Results.Ok(new PagedResult<JournalInfoResponse>(skip, count, items));
    }
}