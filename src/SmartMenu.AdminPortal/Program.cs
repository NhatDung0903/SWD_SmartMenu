using System;
using SmartMenu.AdminPortal.Services;
using SmartMenu.Infrastructure;
using SmartMenu.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddSingleton<IAccessTokenStore, SessionAccessTokenStore>();
builder.Services.AddTransient<BearerTokenHandler>();

builder.Services.AddHttpClient("SmartMenuApi", client =>
{
    var baseUrl = builder.Configuration["Api:BaseUrl"];
    client.BaseAddress = string.IsNullOrWhiteSpace(baseUrl)
        ? new Uri("https://localhost:5001/")
        : new Uri(baseUrl);
})
.AddHttpMessageHandler<BearerTokenHandler>();

builder.Services.AddRazorPages();

var app = builder.Build();

await app.MigrateDatabaseAsync();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

await app.RunAsync();
