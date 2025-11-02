using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Mvc;
using Military_Service.Infrastructure;
using Military_Service.WebUI;
using Ping.Application;
using Ping.WebUI.HangfireJobs;

var builder = WebApplication.CreateBuilder(args);

// ? We already configure DbContext & Identity in DependencyInjection.cs
// var connectionString = builder.Configuration.GetConnectionString("ApplicationDbContextConnection") 
//     ?? throw new InvalidOperationException("Connection string 'ApplicationDbContextConnection' not found.");;
// builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

// ? Remove duplicate Identity registration (conflict with DependencyInjection.cs)
// builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
//     .AddEntityFrameworkStores<ApplicationDbContext>();


// =====================
// Configure Hangfire
// =====================
builder.Services.AddHangfire(configuration => configuration
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new SqlServerStorageOptions
        {
            CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
            SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
            QueuePollInterval = TimeSpan.Zero,
            UseRecommendedIsolationLevel = true,
            DisableGlobalLocks = true
        }));

builder.Services.AddHangfireServer();

// Add services to the container.
builder.Services
    .AddApplicationServices()
    .AddInfrastructureServices(builder.Configuration)
    .AddWebServices(builder);

// Add MVC with antiforgery token validation
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

var app = builder.Build();

// Apply migrations & seed data
var scopeFactory = app.Services.GetRequiredService<IServiceScopeFactory>();
using var scope = scopeFactory.CreateScope();



if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();


// Hangfire Dashboard (optional)
// =====================
app.UseHangfireDashboard("/hangfire");

RecurringJobs.RegisterJobs();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages().WithStaticAssets();

app.Run();
