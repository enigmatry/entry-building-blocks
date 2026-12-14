using Enigmatry.Entry.HealthChecks.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;
using Shouldly;

namespace Enigmatry.Entry.HealthChecks.Tests;

[Category("unit")]
public class StartupExtensionsFixture
{
    [Test]
    public async Task GivenEmptyRequiredToken_WhenMappingHealthCheck_Throws()
    {
        await using var app = WebApplication.CreateBuilder().Build();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { { "HealthChecks:RequiredToken", "" } })
            .Build();

        Should.Throw<InvalidOperationException>(() => app.MapEntryHealthCheck(configuration));
    }
}
