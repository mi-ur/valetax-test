using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using UserService.Contracts.Auth;
using UserService.Core.Services;

namespace UserService.Core.Features.Auth;

public class Authenticate
{
    public sealed class AuthenticateEndpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("user.auth", async ([FromQuery] string code,
                [FromServices] AuthenticateHandler handler,
                CancellationToken ct) => await handler.Handle(code, ct));
        }
    }
}

public sealed class AuthenticateHandler(ITokenService tokenService, IConfiguration configuration)
{
    public Task<IResult> Handle(string code, CancellationToken ct)
    {
        var validCode = configuration["AuthCode"]!;

        if (code != validCode)
            return Task.FromResult(Results.Unauthorized());

        var token = tokenService.GenerateToken();

        return Task.FromResult(Results.Ok(new TokenResponse(token)));
    }
}
