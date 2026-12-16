using Enigmatry.Entry.HealthChecks.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Shouldly;

namespace Enigmatry.Entry.HealthChecks.Tests;

[Category("unit")]
public class StartupExtensionsFixture
{
    [Test]
    public async Task GivenEmptyRequiredToken_WhenMappingHealthCheck_Throws()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Services.AddHealthChecks();
        await using var app = builder.Build();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { { "HealthChecks:RequiredToken", "" } })
            .Build();

        Should.Throw<InvalidOperationException>(() => app.MapEntryHealthCheck(configuration))
            .Message.ShouldContain("HealthChecks:RequiredToken");
    }
}
