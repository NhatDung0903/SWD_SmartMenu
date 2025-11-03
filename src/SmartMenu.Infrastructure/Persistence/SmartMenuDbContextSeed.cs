using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SmartMenu.Domain.DomainModel.Auth;
using SmartMenu.Domain.DomainModel.Devices;
using SmartMenu.Domain.DomainModel.Logging;
using SmartMenu.Domain.DomainModel.Menus;
using SmartMenu.Domain.DomainModel.Payments;
using SmartMenu.Domain.DomainModel.Playlists;
using SmartMenu.Domain.DomainModel.Reports;
using SmartMenu.Domain.DomainModel.Scheduling;
using SmartMenu.Domain.DomainModel.Templates;
using SmartMenu.Infrastructure.Security;

namespace SmartMenu.Infrastructure.Persistence;

public static class SmartMenuDbContextSeed
{
    public static async Task SeedAsync(SmartMenuDbContext context, ILogger logger, CancellationToken cancellationToken = default)
    {
        if (context == null) throw new ArgumentNullException(nameof(context));
        if (logger == null) throw new ArgumentNullException(nameof(logger));

        await SeedRolesAsync(context, logger, cancellationToken);
        var adminUser = await SeedAdminUserAsync(context, logger, cancellationToken);
        await SeedSupportUsersAsync(context, logger, cancellationToken);
        await SeedCatalogAsync(context, adminUser, logger, cancellationToken);
        await SeedDeviceNetworkAsync(context, adminUser, logger, cancellationToken);
        await SeedReportingArtifactsAsync(context, adminUser, logger, cancellationToken);
    }

    private static async Task SeedRolesAsync(SmartMenuDbContext context, ILogger logger, CancellationToken cancellationToken)
    {
        if (await context.Roles.AnyAsync(cancellationToken))
        {
            return;
        }

        var admin = new Role("Administrator");
        admin.UpdatePermissions("[\"users.manage\",\"system.admin\"]");

        var brandManager = new Role("BrandManager");
        brandManager.UpdatePermissions("[\"templates.manage\",\"playlists.manage\"]");

        var storeStaff = new Role("StoreStaff");
        storeStaff.UpdatePermissions("[\"devices.view\",\"playlists.view\"]");

        await context.Roles.AddRangeAsync(new[] { admin, brandManager, storeStaff }, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded default roles.");
    }

    private static async Task<User> SeedAdminUserAsync(SmartMenuDbContext context, ILogger logger, CancellationToken cancellationToken)
    {
        const string adminEmail = "admin@smartmenu.local";
        var admin = await context.Users.FirstOrDefaultAsync(u => u.Email == adminEmail, cancellationToken);
        if (admin != null)
        {
            return admin;
        }

        var adminRoleId = await context.Roles
            .Where(r => r.Name == "Administrator")
            .Select(r => r.Id)
            .FirstAsync(cancellationToken);

        admin = new User("System Administrator", adminEmail, adminRoleId);
        var passwordHasher = new PasswordHasher();
        admin.SetPasswordHash(passwordHasher.Hash("Admin@123"));
        await context.Users.AddAsync(admin, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded default administrator account {Email}.", adminEmail);
        return admin;
    }

    private static async Task SeedSupportUsersAsync(SmartMenuDbContext context, ILogger logger, CancellationToken cancellationToken)
    {
        var passwordHasher = new PasswordHasher();

        var brandManagerRoleId = await context.Roles
            .Where(r => r.Name == "BrandManager")
            .Select(r => r.Id)
            .FirstAsync(cancellationToken);
        var storeStaffRoleId = await context.Roles
            .Where(r => r.Name == "StoreStaff")
            .Select(r => r.Id)
            .FirstAsync(cancellationToken);

        await EnsureUserAsync(context, logger, passwordHasher,
            fullName: "Brand Manager",
            email: "brand.manager@smartmenu.local",
            roleId: brandManagerRoleId,
            password: "Manager@123",
            cancellationToken);

        await EnsureUserAsync(context, logger, passwordHasher,
            fullName: "Store Staff",
            email: "store.staff@smartmenu.local",
            roleId: storeStaffRoleId,
            password: "Staff@123",
            cancellationToken);
    }

    private static async Task EnsureUserAsync(
        SmartMenuDbContext context,
        ILogger logger,
        PasswordHasher passwordHasher,
        string fullName,
        string email,
        Guid roleId,
        string password,
        CancellationToken cancellationToken)
    {
        var existing = await context.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
        if (existing != null)
        {
            return;
        }

        var user = new User(fullName, email, roleId);
        user.SetPasswordHash(passwordHasher.Hash(password));
        await context.Users.AddAsync(user, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded user {Email} with role {RoleId}.", email, roleId);
    }

    private static async Task SeedCatalogAsync(SmartMenuDbContext context, User admin, ILogger logger, CancellationToken cancellationToken)
    {
        if (await context.Categories.AnyAsync(cancellationToken))
        {
            return;
        }

        var beverages = new Category("Beverages");
        var bakery = new Category("Bakery");

        var caramelLatte = new Product("CF-001", "Caramel Latte", beverages.Id);
        caramelLatte.UpdateDetails("Caramel Latte", "Rich espresso with caramel syrup", 65000m, string.Empty, "{}");

        var coldBrew = new Product("CF-002", "Cold Brew", beverages.Id);
        coldBrew.UpdateDetails("Cold Brew", "Slow-steeped cold brew", 55000m, string.Empty, "{}");

        var croissant = new Product("BK-001", "Butter Croissant", bakery.Id);
        croissant.UpdateDetails("Butter Croissant", "Flaky croissant with butter", 35000m, string.Empty, "{}");

        await context.Categories.AddRangeAsync(new[] { beverages, bakery }, cancellationToken);
        await context.Products.AddRangeAsync(new[] { caramelLatte, coldBrew, croissant }, cancellationToken);

        var template = new MenuTemplate(
            "Two Column Promo",
            "{\"layout\":\"two-column\",\"theme\":\"light\"}",
            "{\"supportsVideo\":false}",
            admin.Id);
        var instance = template.CreateInstance(
            "Morning Combo",
            "{\"headline\":\"Morning Combo\",\"items\":[{\"sku\":\"CF-001\"},{\"sku\":\"BK-001\"}]}",
            "1.0",
            TemplateInstanceState.Approved);

        await context.MenuTemplates.AddAsync(template, cancellationToken);

        var playlist = new Playlist("Breakfast Highlights", "Loop for morning service", admin.Id);
        playlist.ChangeStatus(PlaylistStatus.Ready);
        playlist.AddItem(instance.Id, 1, 30);

        await context.Playlists.AddAsync(playlist, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded catalog entities (categories, products, templates, playlists).");
    }

    private static async Task SeedDeviceNetworkAsync(SmartMenuDbContext context, User admin, ILogger logger, CancellationToken cancellationToken)
    {
        if (await context.Stores.AnyAsync(cancellationToken))
        {
            return;
        }

        var store = new Store("Downtown Flagship", "123 Riverside Blvd, Da Nang", admin.Id);
        var device = new Device(store.Id, "TV-0001");
        device.RefreshPairingCode("SM123456");

        await context.Stores.AddAsync(store, cancellationToken);
        await context.Devices.AddAsync(device, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        var playlistId = await context.Playlists.Select(p => p.Id).FirstAsync(cancellationToken);
        var schedule = new Schedule(
            playlistId,
            device.Id,
            DateTimeOffset.UtcNow.AddMinutes(-10),
            DateTimeOffset.UtcNow.AddHours(12),
            "FREQ=DAILY;INTERVAL=1",
            SchedulePriority.Normal);

        await context.Schedules.AddAsync(schedule, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded store, device, and schedule information.");
    }

    private static async Task SeedReportingArtifactsAsync(SmartMenuDbContext context, User admin, ILogger logger, CancellationToken cancellationToken)
    {
        if (await context.ReportSnapshots.AnyAsync(cancellationToken))
        {
            return;
        }

        var report = new ReportSnapshot("Initial Dashboard Snapshot", "{\"devicesOnline\":1,\"activePlaylists\":1}");
        await context.ReportSnapshots.AddAsync(report, cancellationToken);

        var auditLog = new AuditLog(
            admin.Id,
            "Seed",
            nameof(SmartMenuDbContextSeed),
            null,
            "INFO",
            "{\"message\":\"Database seeded\"}");

        await context.AuditLogs.AddAsync(auditLog, cancellationToken);

        var paymentIntent = new PaymentIntent(Guid.NewGuid(), 150000m, "VND", "ZaloPay");
        paymentIntent.UpdateStatus(PaymentStatus.Completed, "ZP-DEMO-001");
        await context.PaymentIntents.AddAsync(paymentIntent, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded reporting snapshot, audit log entry, and sample payment intent.");
    }

}
