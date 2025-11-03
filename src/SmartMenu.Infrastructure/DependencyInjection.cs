using System;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using SmartMenu.Application;
using SmartMenu.Application.Auth;
using SmartMenu.Application.Contracts.Auth;
using SmartMenu.Application.Contracts.Common;
using SmartMenu.Application.Contracts.Devices;
using SmartMenu.Application.Contracts.Integrations;
using SmartMenu.Application.Contracts.Logging;
using SmartMenu.Application.Contracts.Menus;
using SmartMenu.Application.Contracts.Payments;
using SmartMenu.Application.Contracts.Playlists;
using SmartMenu.Application.Contracts.Orders;
using SmartMenu.Application.Contracts.Reports;
using SmartMenu.Application.Contracts.Scheduling;
using SmartMenu.Application.Contracts.Templates;
using SmartMenu.Infrastructure.Notifications;
using SmartMenu.Infrastructure.Persistence;
using SmartMenu.Infrastructure.Persistence.Repositories;
using SmartMenu.Infrastructure.Security;
using SmartMenu.Infrastructure.Services.Auth;
using SmartMenu.Infrastructure.Services.Devices;
using SmartMenu.Infrastructure.Services.Integrations;
using SmartMenu.Infrastructure.Services.Logging;
using SmartMenu.Infrastructure.Services.Menus;
using SmartMenu.Infrastructure.Services.Payments;
using SmartMenu.Infrastructure.Services.Playlists;
using SmartMenu.Infrastructure.Services.Orders;
using SmartMenu.Infrastructure.Services.Reports;
using SmartMenu.Infrastructure.Services.Scheduling;
using SmartMenu.Infrastructure.Services.Templates;

namespace SmartMenu.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddApplicationServices();

        services.AddDbContext<SmartMenuDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("SmartMenu"));
        });

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<SmartMenuDbContext>());
        services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));

        var jwtSection = configuration.GetSection("Jwt");
        services.Configure<JwtSettings>(jwtSection);
        var jwtSettings = jwtSection.Get<JwtSettings>() ?? throw new InvalidOperationException("Missing JWT configuration.");
        var signingKey = Encoding.UTF8.GetBytes(jwtSettings.Secret);

        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(signingKey),
                    ValidateIssuer = !string.IsNullOrWhiteSpace(jwtSettings.Issuer),
                    ValidIssuer = jwtSettings.Issuer,
                    ValidateAudience = !string.IsNullOrWhiteSpace(jwtSettings.Audience),
                    ValidAudience = jwtSettings.Audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });

        services.AddAuthorization();
        services.AddHttpContextAccessor();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<ICurrentUserContext, CurrentUserContext>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserManagementService, UserManagementService>();
        services.AddScoped<ITemplateService, TemplateService>();
        services.AddScoped<IMenuService, MenuService>();
        services.AddScoped<IPlaylistService, PlaylistService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IScheduleService, ScheduleService>();
        services.AddScoped<IDeviceService, DeviceService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddScoped<IReportingService, ReportingService>();
        services.AddScoped<IPOSSyncService, POSSyncService>();
        services.AddScoped<IInventorySyncService, InventorySyncService>();
        services.AddScoped<IPaymentGatewayClient, PaymentGatewayClient>();
        services.AddScoped<INotificationService, NotificationService>();

        // TODO: register caching, background workers, external clients, and configuration options.

        return services;
    }
}
