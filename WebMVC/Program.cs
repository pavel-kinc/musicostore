using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Identity;
using WebMVC;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Localization;
using System.Globalization;
using BusinessLayer.Services.Order;
using BusinessLayer.Services.OrderProduct;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

IConfigurationRoot configuration = new ConfigurationBuilder()
    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
    .AddJsonFile("appsettings.json")
    .Build();

var DBNAME = "musico_store.db";
var mssqlDbName = "Musico-Store-Mssql.db";

var folder = Environment.SpecialFolder.LocalApplicationData;
var dbPath = Path.Join(Environment.GetFolderPath(folder), DBNAME);
var sqliteConnectionString = $"Data Source={dbPath}";
var mssqlConnectionString = $"Server=(localdb)\\mssqllocaldb;Integrated Security=True;MultipleActiveResultSets=True;Database={mssqlDbName};Trusted_Connection=True;";

var useSQLite = configuration["DatabaseType"];

builder.Services.AddDbContextFactory<SeminarDbContext>(options =>
{
    if (useSQLite!.Equals("SQLite"))
    {
        options
            .UseSqlite(
                sqliteConnectionString,
                x => x.MigrationsAssembly("DAL.SQLite.Migrations")
            )
            ;
    }
    else
    {
        options
            .UseSqlServer(
                mssqlConnectionString,
                x => x.MigrationsAssembly("DAL.MSSQL.Migrations")
            )
            ;
    }

    options
        .LogTo(s => System.Diagnostics.Debug.WriteLine(s))
        .UseLazyLoadingProxies()
        ;
});

builder.Services.AddScoped<IManufacturerService, ManufacturerService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IOrderProductService, OrderProductService>();
builder.Services.AddScoped<IUserService, UserService>();

MapsterConfig.Setup();

// Add Identity
// This line adds the default identity system configuration for the specified user and role types to the service container.
builder.Services.AddIdentity<LocalIdentityUser, IdentityRole>(options =>
{
    // Configure other identity options as needed
    options.User.RequireUniqueEmail = true;
})
    .AddEntityFrameworkStores<SeminarDbContext>()
    .AddDefaultTokenProviders();

// Configure Identity options for password policy
builder.Services.Configure<IdentityOptions>(options =>
{

    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;
});

// Configure the application cookie settings.
builder.Services.ConfigureApplicationCookie(options =>
{
    // Sets the path for the login page.
    // When a user attempts to access a resource that requires authentication and they are not authenticated,
    // they will be redirected to this path.
    options.LoginPath = "/Account/Login";
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SeminarDbContext>();
    db.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

using (var scope = app.Services.CreateScope())
{
    await SeedRoles(scope.ServiceProvider);
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseMiddleware<WebAPI.Middlewares.RequestLoggingMiddleware>("MVC");


var supportedCultures = new[] { "en-US", "cs-CZ", };
var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en-US"),
    SupportedCultures = supportedCultures.Select(c => new CultureInfo(c)).ToList(),
    SupportedUICultures = supportedCultures.Select(c => new CultureInfo(c)).ToList()
};

app.UseRequestLocalization(localizationOptions);

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();


async Task SeedRoles(IServiceProvider serviceProvider)
{
    var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        await roleManager.CreateAsync(new IdentityRole("Admin"));
    }

    if (!await roleManager.RoleExistsAsync("User"))
    {
        await roleManager.CreateAsync(new IdentityRole("User"));
    }
}