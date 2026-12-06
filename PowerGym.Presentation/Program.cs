using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Data.Seed;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Connection string 'Default' was not found.");

PowerGymDbContextFactory.Initialize(connectionString);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Home/Error");
//}
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Until we introduce Dependency Injection, the context is built manually.
using (var context = PowerGymDbContextFactory.Create())
{
    await DatabaseSeeder.SeedAsync(context);
}

app.Run();
