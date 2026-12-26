using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;

namespace CleanArchitecture.AppHost;

/// <summary>
/// The values that keep this project's local stack apart from other projects built from the same
/// template. Bound from the <c>Project</c> section of <c>appsettings.json</c>.
/// </summary>
internal sealed partial class ProjectSettings
{
    private const string SectionName = "Project";

    /// <summary>Prefix for Docker volumes. Two projects sharing it would open the same database files.</summary>
    public string Name { get; init; } = string.Empty;

    public string DatabaseName { get; init; } = string.Empty;

    public PortSettings Ports { get; init; } = new();

    internal static ProjectSettings Load(IConfiguration configuration)
    {
        ProjectSettings settings = configuration.GetRequiredSection(SectionName).Get<ProjectSettings>() ?? new ProjectSettings();

        string[] errors = [.. settings.Validate()];

        return errors.Length == 0
            ? settings
            : throw new InvalidOperationException(
                $"Invalid '{SectionName}' section in the AppHost's appsettings.json:{Environment.NewLine}  {string.Join($"{Environment.NewLine}  ", errors)}");
    }

    private IEnumerable<string> Validate()
    {
        if (!VolumeNamePattern().IsMatch(Name))
        {
            yield return $"{nameof(Name)} must start with a letter or digit and contain only letters, digits, '_', '.' or '-'.";
        }

        if (string.IsNullOrWhiteSpace(DatabaseName))
        {
            yield return $"{nameof(DatabaseName)} is required.";
        }

        (string Name, int Port)[] ports = [.. Ports.Configured()];

        foreach ((string name, int port) in ports.Where(p => p.Port is < 1 or > 65535))
        {
            yield return $"{nameof(Ports)}:{name} must be between 1 and 65535, but is {port}.";
        }

        foreach (IGrouping<int, string> clash in ports.GroupBy(p => p.Port, p => p.Name).Where(g => g.Key > 0 && g.Count() > 1))
        {
            yield return $"{nameof(Ports)}: {string.Join(" and ", clash)} are both set to {clash.Key}.";
        }
    }

    [GeneratedRegex("^[a-zA-Z0-9][a-zA-Z0-9_.-]*$")]
    private static partial Regex VolumeNamePattern();
}

internal sealed class PortSettings
{
    public int Dashboard { get; init; }

    public int DashboardOtlp { get; init; }

    public int Admin { get; init; }

    public int ApiHttps { get; init; }

    public int ApiHttp { get; init; }

    /// <summary>Null lets Aspire pick a free port on the first run and reuse it afterwards.</summary>
    public int? Keycloak { get; init; }

    /// <inheritdoc cref="Keycloak"/>
    public int? Postgres { get; init; }

    internal IEnumerable<(string Name, int Port)> Configured()
    {
        yield return (nameof(Dashboard), Dashboard);
        yield return (nameof(DashboardOtlp), DashboardOtlp);
        yield return (nameof(Admin), Admin);
        yield return (nameof(ApiHttps), ApiHttps);
        yield return (nameof(ApiHttp), ApiHttp);

        if (Keycloak is int keycloak)
        {
            yield return (nameof(Keycloak), keycloak);
        }

        if (Postgres is int postgres)
        {
            yield return (nameof(Postgres), postgres);
        }
    }
}
