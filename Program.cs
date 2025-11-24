using Microsoft.EntityFrameworkCore;
using CaughtOnJob.Data;
using CaughtOnJob.Models;
using CaughtOnJob.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews()
    .AddRazorRuntimeCompilation();

// Register Email Service
builder.Services.AddScoped<IEmailService, EmailService>();

// Configure PORT for Railway (only apply if NOT local development)
var railwayPort = Environment.GetEnvironmentVariable("PORT");
if (!builder.Environment.IsDevelopment() && !string.IsNullOrEmpty(railwayPort))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{railwayPort}");
}

// Build connection string from Railway environment variables
string? connectionString = null;
string? password = null;

// Try DATABASE_URL first (Railway v2 format)
var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
Console.WriteLine($"DATABASE_URL exists: {!string.IsNullOrEmpty(databaseUrl)}");

if (!string.IsNullOrEmpty(databaseUrl) && databaseUrl.StartsWith("mysql://"))
{
    try
    {
        var uri = new Uri(databaseUrl);
        var credentials = uri.UserInfo.Split(':');
        password = credentials.Length > 1 ? credentials[1] : "";

        connectionString = $"Server={uri.Host};Port={uri.Port};Database={uri.AbsolutePath.TrimStart('/')};User Id={credentials[0]};Password={password};SslMode=Preferred;";
        Console.WriteLine($"Using DATABASE_URL: {uri.Host}:{uri.Port}/{uri.AbsolutePath.TrimStart('/')}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Failed to parse DATABASE_URL: {ex.Message}");
    }
}

// Fallback to individual variables
if (string.IsNullOrEmpty(connectionString))
{
    var host = Environment.GetEnvironmentVariable("MYSQLHOST");
    var mysqlPort = Environment.GetEnvironmentVariable("MYSQLPORT");
    var database = Environment.GetEnvironmentVariable("MYSQLDATABASE");
    var user = Environment.GetEnvironmentVariable("MYSQLUSER");
    password = Environment.GetEnvironmentVariable("MYSQLPASSWORD");

    Console.WriteLine($"MYSQLHOST: {host}");
    Console.WriteLine($"MYSQLPORT: {mysqlPort}");
    Console.WriteLine($"MYSQLDATABASE: {database}");
    Console.WriteLine($"MYSQLUSER: {user}");
    Console.WriteLine($"MYSQLPASSWORD exists: {!string.IsNullOrEmpty(password)}");

    if (!string.IsNullOrEmpty(host))
    {
        connectionString = $"Server={host};Port={mysqlPort};Database={database};User Id={user};Password={password};SslMode=Preferred;";
    }
}

// Last fallback to appsettings.json
if (string.IsNullOrEmpty(connectionString))
{
    connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    Console.WriteLine($"Using appsettings.json: {!string.IsNullOrEmpty(connectionString)}");
}

if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException(
        "No MySQL connection string found."
    );
}

Console.WriteLine($"Final connection string configured (password hidden)");

// Configure MySQL Database with static version
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 21))));

// Add Identity services
builder.Services.AddIdentity<ApplicationUser, Microsoft.AspNetCore.Identity.IdentityRole>(options =>
{
    options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
    options.User.RequireUniqueEmail = true;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Add session support
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Database migration and seeding
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();

        Console.WriteLine("Applying database migrations...");
        await context.Database.MigrateAsync();
        Console.WriteLine("Migrations applied successfully.");

        Console.WriteLine("Seeding database...");
        await CaughtOnJob.Data.SeedData.InitializeAsync(services);
        Console.WriteLine("Database seeded successfully.");
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred during database setup.");
        Console.WriteLine($"Database error: {ex.Message}");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
