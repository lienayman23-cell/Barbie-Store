
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration
    .GetConnectionString("Barbie_StoreContext")
    ?? throw new InvalidOperationException(
        "Connection string 'Barbie_StoreContext' not found.");

builder.Services.AddDbContext<Barbie_StoreContext>(options =>
    options.UseSqlServer(connectionString));

// Add services to the container.
builder.Services.AddControllersWithViews();

// Session storage
builder.Services.AddDistributedMemoryCache();

// Enable Session - Unit 3, Slide 84
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(1);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

// Unit 3, Slide 84
app.UseStaticFiles();

app.UseRouting();

// Enable Session - Unit 3, Slide 84
app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();

// Start from Login - Unit 3, Slide 84
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=usersaccounts}/{action=login}/{id?}")
    .WithStaticAssets();

app.Run();
