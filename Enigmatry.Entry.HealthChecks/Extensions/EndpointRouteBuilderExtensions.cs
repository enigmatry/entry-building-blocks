using System;
using Enigmatry.Entry.HealthChecks.Authorization;
using JetBrains.Annotations;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Enigmatry.Entry.HealthChecks.Extensions;

[PublicAPI]
public static class StartupExtensions
{
    [Obsolete("Use MapEntryHealthCheck instead")]
    public static void AppMapHealthCheck(this IEndpointRouteBuilder endpoints, IConfiguration configuration) => endpoints.MapEntryHealthCheck(configuration);

    public static void MapEntryHealthCheck(this IEndpointRouteBuilder endpoints, IConfiguration configuration)
    {
        var settings = configuration.ResolveHealthCheckSettings();
        var options = new HealthCheckOptions
        {
            // Specify a custom ResponseWriter, so we can return json with additional information,
            // Otherwise it will just return plain text with the status.
            ResponseWriter = WriteResponse,
            ResultStatusCodes =
            {
                [HealthStatus.Healthy] = StatusCodes.Status200OK,
                [HealthStatus.Degraded] = StatusCodes.Status200OK,
                [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable
            }
        };

        // The pipeline MapHealthChecks builds, with the token check in front of it.
        var pipeline = endpoints.CreateApplicationBuilder()
            .UseMiddleware<HealthCheckTokenMiddleware>(settings.RequiredToken)
            .UseMiddleware<HealthCheckMiddleware>(Options.Create(options))
            .Build();

        endpoints.Map("/healthcheck", pipeline)
            .WithDisplayName("Health checks")
            .WithMetadata(new OutputCacheAttribute { NoStore = true })
            .AllowAnonymous();
    }

    private static async Task WriteResponse(HttpContext context, HealthReport report) =>
        await context.Response.WriteAsJsonAsync(
            new
            {
                status = report.Status.ToString(),
                entries = report.Entries.Select(keyValuePair =>
                    new { key = keyValuePair.Key, value = keyValuePair.Value.Status.ToString() })
            }, new JsonSerializerOptions { WriteIndented = true });
}
