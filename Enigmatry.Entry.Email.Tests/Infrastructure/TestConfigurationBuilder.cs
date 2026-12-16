using Microsoft.Extensions.Configuration;
using NUnit.Framework;

namespace Enigmatry.Entry.Email.Tests.Infrastructure;

public static class TestConfigurationBuilder
{
    public static IConfiguration Build(params KeyValuePair<string, string?>[] smtpSettings)
    {
        var configurationBuilder = new ConfigurationBuilder();

        var dict = new Dictionary<string, string?>
        {
            {"App:Smtp:UsePickupDirectory", "true"},
            {"App:Smtp:PickupDirectoryLocation", GetSmtpPickupDirectoryLocation()},
        };

        foreach (var (name, value) in smtpSettings)
        {
            dict[$"App:Smtp:{name}"] = value;
        }

        configurationBuilder.AddInMemoryCollection(dict);
        return configurationBuilder.Build();
    }

    private static string GetSmtpPickupDirectoryLocation() => TestContext.CurrentContext.TestDirectory;
}
