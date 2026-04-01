using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProfileTrust.Data;
using ProfileTrust.Models;
using Serilog;

// Create a WebApplication builder with command-line arguments
var builder = WebApplication.CreateBuilder(args);

// Retrieve the database connection string from configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.'");

// Configure Serilog for logging to both console and rolling log files
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("Logs/profiletrust-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();
builder.Host.UseSerilog();

// Register ApplicationDbContext with MySQL provider for Entity Framework Core
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Register ASP.NET Core Identity services with custom password policy
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 8;
    options.Password.RequiredUniqueChars = 1;
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Register support for controllers with views (MVC and Razor Pages)
builder.Services.AddControllersWithViews();

// Build the WebApplication instance
var app = builder.Build();

// Configure middleware pipeline based on environment
if (app.Environment.IsDevelopment())
{
    // Development-specific middleware can be enabled here if needed
}
else
{
    // Use HTTP Strict Transport Security (HSTS) in production
    app.UseHsts();
}

// Enforce HTTPS redirection for all requests
app.UseHttpsRedirection();

// Enable serving static files (wwwroot)
app.UseStaticFiles();

// Enable routing for endpoint mapping
app.UseRouting();

// Enable authentication and authorization middleware
app.UseAuthentication();
app.UseAuthorization();

// Enable Serilog request logging for HTTP requests
app.UseSerilogRequestLogging();

// Map the default controller route (Home/Index)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Start the application
app.Run();
