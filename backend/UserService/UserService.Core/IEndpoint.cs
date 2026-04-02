using Microsoft.AspNetCore.Routing;

namespace UserService.Core;

public interface IEndpoint
{
    void MapEndpoint(IEndpointRouteBuilder app);
}