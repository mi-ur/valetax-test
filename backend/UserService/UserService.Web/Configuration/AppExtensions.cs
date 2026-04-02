using UserService.Web.Configuration.Endpoints;
using UserService.Web.Configuration.Middlewares;

namespace UserService.Web.Configuration;

public static class AppExtensions
{
    public static IApplicationBuilder Configure(this WebApplication app)
    {
        app.UseExceptionMiddleware();

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "UserService V1");
        });

        var apiGroup = app.MapGroup("/api").WithOpenApi();
        app.MapEndpoints(apiGroup);

        return app;
    }
}