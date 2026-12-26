using Aspire.Hosting.Dotnet;
using Microsoft.Extensions.Configuration;

namespace CleanArchitecture.AppHost.Environments;

internal static class DevelopmentEnvironmentExtensions
{
    internal static void ConfigureDevelopmentEnvironment(this IDistributedApplicationBuilder builder, ProjectSettings project)
    {
        PortSettings ports = project.Ports;
        string adminUrl = $"http://localhost:{ports.Admin}";
        string apiUrl = $"https://localhost:{ports.ApiHttps}";

        ConfigureDashboard(builder.Configuration, ports);

        IResourceBuilder<PostgresDatabaseResource> postgres = builder.AddPostgres("postgres", port: ports.Postgres)
            .WithDataVolume($"{project.Name}-postgres-data")
            .WithPgAdmin()
            .WithLifetime(ContainerLifetime.Persistent)
            .AddDatabase(ResourceNames.PostgresDatabase, project.DatabaseName);

        IResourceBuilder<ParameterResource> username =
            builder.AddParameter("keycloakAdminUsername", "admin");

        IResourceBuilder<ParameterResource> password =
            builder.AddParameter("keycloakAdminPassword", "admin", secret: true);

        // Persisted so it stays stable across runs: the realm import is IGNORE_EXISTING,
        // so Keycloak keeps whatever secret it saw on first import.
        IResourceBuilder<ParameterResource> adminClientSecret = builder.AddParameter(
            "keycloakClientSecret",
            new GenerateParameterDefault { MinLength = 32, Special = false },
            secret: true,
            persist: true);

        // Without a configured port, Aspire picks a free one on the first run, saves it in the secrets
        // store keyed by this project's UserSecretsId, and reuses it without re-checking that it is free.
        // Another AppHost with the same UserSecretsId would therefore be given the same port.
        IResourceBuilder<KeycloakResource> keycloak = builder.AddKeycloak("keycloak", ports.Keycloak, username, password)
            .WithRealmImport("./Realms")
            .WithEnvironment(AppHostConstants.KeycloakClientSecretVariable, adminClientSecret)
            // Fill the redirect URL placeholders in the realm export, which is only read on first import.
            .WithEnvironment("ADMIN_URL", adminUrl)
            .WithEnvironment("API_URL", apiUrl)
            .WithBindMount("./Keycloak/quarkus.properties", "/opt/keycloak/conf/quarkus.properties", isReadOnly: true)
            .WithDataVolume()
            .WithOtlpExporter()
            .WithLifetime(ContainerLifetime.Persistent);

        // The port is only known at run time, so these override the URLs in the API's
        // appsettings.Development.json and the admin's .env.local.
        ReferenceExpression keycloakIssuer = ReferenceExpression.Create(
            $"{keycloak.GetEndpoint("http")}/realms/{AppHostConstants.KeycloakDevelopmentRealm}");
        ReferenceExpression keycloakAuthorizationUrl = ReferenceExpression.Create(
            $"{keycloakIssuer}/protocol/openid-connect/auth");

        IResourceBuilder<DotnetProjectResource> migrator = builder.AddDotnetProject(ResourceNames.DbMigrator, AppHostConstants.DbMigratorProjectPath)
            .WithReference(postgres)
            .WaitFor(postgres);

        IResourceBuilder<DotnetProjectResource> apiProject = builder.AddDotnetProject(ResourceNames.Api, AppHostConstants.ApiProjectPath)
            .WithEndpoint("https", endpoint => endpoint.Port = ports.ApiHttps, createIfNotExists: false)
            .WithEndpoint("http", endpoint => endpoint.Port = ports.ApiHttp, createIfNotExists: false)
            .WithReference(postgres)
            .WaitFor(postgres)
            .WaitFor(migrator)
            .WithReference(keycloak)
            .WaitFor(keycloak)
            .WithEnvironment("Keycloak__ValidIssuers", keycloakIssuer)
            .WithEnvironment("Keycloak__AuthorizationUrl", keycloakAuthorizationUrl)
            .WithEnvironment("Keycloak__TokenUrl", ReferenceExpression.Create($"{keycloakIssuer}/protocol/openid-connect/token"))
            .WithEnvironment("ScalarApi__AuthorizationUrl", keycloakAuthorizationUrl);

        builder.AddNodeApp(ResourceNames.Admin, AppHostConstants.AdminAppRelativePath, AppHostConstants.NextJsEntryPoint)
            // No fixed target port: two projects both listening on Next's default 3000 would cross over,
            // with one project's admin URL serving the other project's app.
            .WithHttpEndpoint(port: ports.Admin, env: "PORT")
            .WithArgs("dev")
            .WithPnpm()
            .WithEnvironment(AppHostConstants.KeycloakClientSecretVariable, adminClientSecret)
            .WithEnvironment("KEYCLOAK_ISSUER", keycloakIssuer)
            .WithEnvironment("NEXTAUTH_URL", adminUrl)
            .WithEnvironment("API_BASE_URL", apiProject.GetEndpoint("http"))
            .WithReference(apiProject)
            .WaitFor(apiProject);
    }

    /// <summary>
    /// Applies the configured dashboard ports. An address that is already set, for example by an
    /// environment variable or by an IDE that picks its own telemetry port, wins.
    /// </summary>
    private static void ConfigureDashboard(ConfigurationManager configuration, PortSettings ports)
    {
        configuration["ASPNETCORE_URLS"] ??= $"https://localhost:{ports.Dashboard}";
        configuration["ASPIRE_DASHBOARD_OTLP_ENDPOINT_URL"] ??= $"https://localhost:{ports.DashboardOtlp}";
    }
}
