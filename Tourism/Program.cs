using System.IO;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Tourism.IRepository;
using Tourism.Models;
using Tourism.Repository;

var builder = WebApplication.CreateBuilder(args);

// ----------------------------- Controllers -----------------------------
builder.Services.AddControllersWithViews();

// ----------------------------- Session -----------------------------
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ----------------------------- Authentication & Authorization -----------------------------
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Tourism/Login";
        options.AccessDeniedPath = "/Home/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
    });

builder.Services.AddAuthorization();

// ----------------------------- DbContext -----------------------------
var mysqlConn = builder.Configuration.GetConnectionString("Con");
if (!string.IsNullOrEmpty(mysqlConn))
{
    builder.Services.AddDbContext<TourismDbContext>(options =>
        options.UseMySql(mysqlConn, ServerVersion.AutoDetect(mysqlConn)));
}
else
{
    throw new InvalidOperationException("No DB connection string found. Set connection string 'Con' for MySQL or uncomment SQL Server block.");
}

// ----------------------------- Data Protection -----------------------------
try
{
    var keyDir = new DirectoryInfo(@"C:\SharedKeys");
    if (!keyDir.Exists) keyDir.Create();

    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(keyDir)
        .SetApplicationName("Tourism");
}
catch
{
    builder.Services.AddDataProtection()
        .SetApplicationName("Tourism");
}

// ----------------------------- Dependency Injection -----------------------------
// Generic repository
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Concrete repositories (register all concrete interfaces you use in controllers)
builder.Services.AddScoped<ITouristRepository, TouristRepository>();
builder.Services.AddScoped<IMerchantRepository, MerchantRepository>();
builder.Services.AddScoped<IAdminRepository, AdminRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ITourGuideRepository, TourGuideRepository>();
builder.Services.AddScoped<ITripRepository, TripRepository>();
builder.Services.AddScoped<ITourismRepository, TourismRepository>();
builder.Services.AddScoped<IHotelRepository, HotelRepository>();
builder.Services.AddScoped<IRoomRepository, RoomRepository>();
builder.Services.AddScoped<IRestaurantRepository, RestaurantRepository>();

// *** The missing registration causing your new error: ***
builder.Services.AddScoped<IMealRepository, MealRepository>();

// If you have other specific repos, register them similarly:
 builder.Services.AddScoped<ITableRepository, TableRepository>();
 builder.Services.AddScoped<ICreditCardRepository, CreditCardRepository>();

// ----------------------------- Build App -----------------------------
var app = builder.Build();

// ----------------------------- Seed Default Data -----------------------------
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<TourismDbContext>();

    if (!context.Admins.Any())
    {
        var admin = new Admin { email = "admin@tourism.com" };
        var hasher = new PasswordHasher<Admin>();
        admin.passwordHash = hasher.HashPassword(admin, "admin123");

        context.Admins.Add(admin);
        context.SaveChanges();
    }


    if (!context.Tourists.Any())
    {
        var tourist = new Tourist
        {
            firstName = "Test",
            LastName = "Tourist",
            email = "tourist@test.com",
            age = 30,
            gender = "Male",
            nationality = "Egyptian",
            phoneNumber = "01000000000",
            address = "Cairo, Egypt",
            balance = 1000.00
        };


        var hasher = new PasswordHasher<Tourist>();
        tourist.passwordHash = hasher.HashPassword(tourist, "tourist123"); // 🚨 كلمة مرور السائح الافتراضية

        context.Tourists.Add(tourist);
        context.SaveChanges();
    }
}

// ----------------------------- Middleware -----------------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

// ----------------------------- Routes -----------------------------
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Tourism}/{action=Index}/{id?}");

app.Run();
