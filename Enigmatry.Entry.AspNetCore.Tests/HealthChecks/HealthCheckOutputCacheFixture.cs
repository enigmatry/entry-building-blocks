using System.Net;
using Enigmatry.Entry.HealthChecks.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace Enigmatry.Entry.AspNetCore.Tests.HealthChecks;

[Category("integration")]
internal class HealthCheckOutputCacheFixture
{
    [Test]
    public async Task GivenGroupWithOutputCache_WhenTokenIsMissing_CachedReportIsNotServed()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            { "HealthChecks:MaximumAllowedMemoryInMegaBytes", "2000" },
            { "HealthChecks:RequiredToken", "a-token" }
        });
        builder.Services.AddEntryHealthChecks(builder.Configuration);
        builder.Services.AddOutputCache();
        await using var app = builder.Build();
        app.UseOutputCache();
        app.MapGroup("")
            .WithMetadata(new OutputCacheAttribute { Duration = 60, VaryByQueryKeys = ["other"] })
            .MapEntryHealthCheck(app.Configuration);
        await app.StartAsync();
        using var client = app.GetTestClient();

        var responseWithToken = await client.GetAsync("healthcheck?token=a-token");
        var responseWithoutToken = await client.GetAsync("healthcheck");

        responseWithToken.StatusCode.ShouldBe(HttpStatusCode.OK);
        responseWithoutToken.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
