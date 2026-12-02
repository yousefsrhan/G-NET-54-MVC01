using Microsoft.EntityFrameworkCore;
using PowerGym.Presentation.Data;
using PowerGym.Presentation.Data.Seed;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<PowerGymDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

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
// till we learn Dependency Injection , we will use scope
var scope = app.Services.CreateScope();
var dbContext = scope.ServiceProvider.GetRequiredService<PowerGymDbContext>();
await DatabaseSeeder.SeedAsync(dbContext);
app.Run();
