using CleanArchitecture.AppHost;
using CleanArchitecture.AppHost.Environments;
using Microsoft.Extensions.Hosting;

IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(args);

ProjectSettings project = ProjectSettings.Load(builder.Configuration);

if (builder.Environment.IsDevelopment())
{
    builder.ConfigureDevelopmentEnvironment(project);
}
else
{
    builder.ConfigureProductionEnvironment(project);
}

await builder.Build().RunAsync().ConfigureAwait(false);
