using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SmartMenu.Infrastructure.Persistence;

namespace SmartMenu.Infrastructure.Extensions;

public static class HostMigrationExtensions
{
    public static async Task MigrateDatabaseAsync(this IHost host, CancellationToken cancellationToken = default)
    {
        await using var scope = host.Services.CreateAsyncScope();
        var services = scope.ServiceProvider;
        var context = services.GetRequiredService<SmartMenuDbContext>();
        var logger = services.GetRequiredService<ILogger<SmartMenuDbContext>>();

        await context.Database.MigrateAsync(cancellationToken);
        await SmartMenuDbContextSeed.SeedAsync(context, logger, cancellationToken);
    }
}
