using Microsoft.Extensions.Configuration;
using System;
using System.Diagnostics.CodeAnalysis;

namespace Enigmatry.Entry.HealthChecks.Extensions;

internal static class ConfigurationExtensions
{
    // An empty token would make the health check endpoint anonymous.
    internal static Settings ResolveHealthCheckSettings(this IConfiguration configuration)
    {
        var settings = configuration.ResolveFrom<Settings>(Settings.SectionName);
        return string.IsNullOrWhiteSpace(settings.RequiredToken)
            ? throw new InvalidOperationException($"Configuration value '{Settings.SectionName}:{nameof(Settings.RequiredToken)}' is empty.")
            : settings;
    }

    // TODO: remove this and replace it with utility from utilities library when https://jira.enigmatry.com/browse/ETL-349 is done
    [ExcludeFromCodeCoverage]
    private static T ResolveFrom<T>(this IConfiguration configuration, string sectionName)
    {
        var sectionSettings = configuration.GetSection(sectionName).Get<T>();
        return sectionSettings == null
            ? throw new InvalidOperationException($"Section is missing from configuration. Section Name: {sectionName}")
            : sectionSettings;
    }
}
