using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using UserService.Contracts.Journal;
using UserService.Core.Repositories;

namespace UserService.Core.Features.Journal;

public class GetJournalRecord
{
    public sealed class GetEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("user.journal.getSingle", async ([FromQuery] Guid id,
                [FromServices] GetJournalRecordHandler handler,
                CancellationToken ct) => await handler.Handle(id, ct))
                .RequireAuthorization();
        }
    }
}

public sealed class GetJournalRecordHandler(IUserReadDbContext db)
{
    public async Task<IResult> Handle(Guid id, CancellationToken ct)
    {
        var journal = await db.JournalsQuery
            .Where(x => x.Id == id)
            .Select(x => new JournalResponse(x.Id, x.EventId, x.CreatedAt, x.StackTrace))
            .FirstOrDefaultAsync(ct);

        if (journal is null)
            return Results.NotFound($"Journal record '{id}' not found.");

        return Results.Ok(journal);
    }
}