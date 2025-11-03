using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace SmartMenu.Infrastructure.Persistence;

public class SmartMenuDbContextFactory : IDesignTimeDbContextFactory<SmartMenuDbContext>
{
    public SmartMenuDbContext CreateDbContext(string[] args)
    {
        var configuration = BuildConfiguration();
        var connectionString = configuration.GetConnectionString("SmartMenu")
            ?? configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'SmartMenu' not found.");

        var optionsBuilder = new DbContextOptionsBuilder<SmartMenuDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new SmartMenuDbContext(optionsBuilder.Options);
    }

    private static IConfiguration BuildConfiguration()
    {
        var basePath = Directory.GetCurrentDirectory();
        var builder = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile(Path.Combine("..", "..", "appsettings.json"), optional: true)
            .AddEnvironmentVariables();

        return builder.Build();
    }
}
