using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Data.Seed;
using PowerGym.DataAccess.Repositories;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<PowerGymDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// Repositories
builder.Services.AddScoped<IPlanRepository, PlanRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<IHealthRecordRepository, HealthRecordRepository>();
builder.Services.AddScoped<ISessionRepository, SessionRepository>();
builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
builder.Services.AddScoped<IMemberSessionRepository, MemberSessionRepository>();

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
