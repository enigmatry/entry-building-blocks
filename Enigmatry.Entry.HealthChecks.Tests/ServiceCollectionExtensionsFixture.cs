using Enigmatry.Entry.HealthChecks.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Shouldly;

namespace Enigmatry.Entry.HealthChecks.Tests;

[Category("unit")]
public class ServiceCollectionExtensionsFixture
{
    [TestCase("")]
    [TestCase(" ")]
    public void GivenEmptyRequiredToken_WhenAddingHealthChecks_Throws(string requiredToken)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { { "HealthChecks:RequiredToken", requiredToken } })
            .Build();

        Should.Throw<InvalidOperationException>(() => new ServiceCollection().AddEntryHealthChecks(configuration));
    }
}
