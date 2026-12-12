using Microsoft.EntityFrameworkCore;
using PowerGym.Business.Services.Members;
using PowerGym.Business.Services.Plans;
using PowerGym.Business.Services.Trainers;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Data.Seed;
using PowerGym.DataAccess.Entities;
using PowerGym.DataAccess.Repositories;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<PowerGymDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// Repositories
builder.Services.AddScoped<IGenericRepository<Plan>, PlanRepository>();
builder.Services.AddScoped<IGenericRepository<Trainer>, TrainerRepository>();
builder.Services.AddScoped<IGenericRepository<Member>, MemberRepository>();
builder.Services.AddScoped<IMemberRepository, MemberRepository>();

// Business services
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<IPlanService, PlanService>();
builder.Services.AddScoped<ITrainerService, TrainerService>();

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
