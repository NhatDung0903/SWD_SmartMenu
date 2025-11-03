using Microsoft.EntityFrameworkCore;
using SmartMenu.Domain.DomainModel.Auth;
using SmartMenu.Domain.DomainModel.Devices;
using SmartMenu.Domain.DomainModel.Integrations;
using SmartMenu.Domain.DomainModel.Logging;
using SmartMenu.Domain.DomainModel.Menus;
using SmartMenu.Domain.DomainModel.Orders;
using SmartMenu.Domain.DomainModel.Payments;
using SmartMenu.Domain.DomainModel.Playlists;
using SmartMenu.Domain.DomainModel.Reports;
using SmartMenu.Domain.DomainModel.Scheduling;
using SmartMenu.Domain.DomainModel.Templates;

namespace SmartMenu.Infrastructure.Persistence;

public class SmartMenuDbContext(DbContextOptions<SmartMenuDbContext> options) : DbContext(options), SmartMenu.Application.Contracts.Common.IUnitOfWork
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<MenuTemplate> MenuTemplates => Set<MenuTemplate>();
    public DbSet<TemplateInstance> TemplateInstances => Set<TemplateInstance>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductPriceHistory> ProductPriceHistory => Set<ProductPriceHistory>();
    public DbSet<Playlist> Playlists => Set<Playlist>();
    public DbSet<PlaylistItem> PlaylistItems => Set<PlaylistItem>();
    public DbSet<MenuOrder> MenuOrders => Set<MenuOrder>();
    public DbSet<MenuOrderItem> MenuOrderItems => Set<MenuOrderItem>();
    public DbSet<Schedule> Schedules => Set<Schedule>();
    public DbSet<Store> Stores => Set<Store>();
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<PaymentIntent> PaymentIntents => Set<PaymentIntent>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<ReportSnapshot> ReportSnapshots => Set<ReportSnapshot>();
    public DbSet<IntegrationEventLog> IntegrationEvents => Set<IntegrationEventLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SmartMenuDbContext).Assembly);
    }

    async Task<int> SmartMenu.Application.Contracts.Common.IUnitOfWork.SaveChangesAsync(CancellationToken cancellationToken)
    {
        return await base.SaveChangesAsync(cancellationToken);
    }
}
