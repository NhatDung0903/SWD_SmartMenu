using Microsoft.Extensions.Hosting;
using SmartMenu.BackgroundJobs;
using SmartMenu.Infrastructure;
using SmartMenu.Infrastructure.Extensions;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddHostedService<Worker>();

var host = builder.Build();

await host.MigrateDatabaseAsync();

await host.RunAsync();
