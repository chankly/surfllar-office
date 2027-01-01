using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Persistence.Identity;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace HSoft.SurfllarSchool.Api.Extensions
{
    public static class WebApplicationExtensions
    {
        public static async Task Configure(this WebApplication app)
        {
            var swaggerEndpoint = "swagger";

            app.UseExceptionHandler();
            app.UseStaticFiles();
            app.UseSwagger(c =>
                c.RouteTemplate = $"{swaggerEndpoint}/{{documentName}}/swagger.json"
            );
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint($"/{swaggerEndpoint}/v1/swagger.json", $"{Domain.Constants.Application.ApiName} v{Domain.Constants.Application.Version}");
                c.InjectStylesheet("/swagger/custom.css");
            });
            app.Use(async (context, next) =>
            {
                context.Request.EnableBuffering();
                await next();
            });
            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseCors("Frontend");

            app.Use(async (context, next) =>
            {
                if (IsBlockedIdentityEndpoint(context.Request.Path))
                {
                    context.Response.StatusCode = StatusCodes.Status404NotFound;
                    return;
                }

                await next();
            });

            app.UseAuthentication();

            app.Use(async (context, next) =>
            {
                if (context.User.Identity?.IsAuthenticated == true)
                {
                    var userIdValue = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
                    if (!Guid.TryParse(userIdValue, out var monitorId))
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        return;
                    }

                    var monitorRepository = context.RequestServices.GetRequiredService<IMonitorRepository>();
                    if (!await monitorRepository.ExistsActiveAsync(monitorId, context.RequestAborted))
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        return;
                    }
                }

                await next();
            });

            app.UseAuthorization();
            app.MapControllers();
            app.MapGroup("/identity").MapIdentityApi<ApplicationUser>().AllowAnonymous();
        }

        public static void LogRuntimeInformation(this WebApplication app)
        {
            var logger = app.Services.GetRequiredService<ILogger<WebApplication>>();
            logger.LogWarning("Application started. Environment: {Environment}", app.Environment.EnvironmentName);
            logger.LogInformation("Application started. Environment: {Environment}", app.Environment.EnvironmentName);
        }

        private static bool IsBlockedIdentityEndpoint(PathString path)
        {
            var value = path.Value;
            if (string.IsNullOrEmpty(value))
                return false;

            if (!value.StartsWith("/identity", StringComparison.OrdinalIgnoreCase))
                return false;

            return !value.Equals("/identity/login", StringComparison.OrdinalIgnoreCase)
                && !value.Equals("/identity/refresh", StringComparison.OrdinalIgnoreCase);
        }
    }
}
