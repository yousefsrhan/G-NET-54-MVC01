using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;
using PowerGym.DataAccess.Entities.Enums;
namespace PowerGym.DataAccess.Data.Seed;

public static class TrainerSeeder
{
    public static async Task SeedAsync(PowerGymDbContext context)
    {
        if (await context.Trainers.IgnoreQueryFilters().AnyAsync()) return;

        var trainers = new List<Trainer>
        {
            new()
            {
                Name = "Omar Khaled",
                Email = "omar.khaled@powergym.com",
                Phone = "01011112222",
                DateOfBirth = new DateOnly(1994, 5, 12),
                Gender = "Male",
                Specialty = Specialty.Yoga,
                Address = new Address { BuildingNumber = 14, Street = "El-Galaa St", City = "Mansoura" }
            },
            new()
            {
                Name = "Mariam Tarek",
                Email = "mariam.tarek@powergym.com",
                Phone = "01122223333",
                DateOfBirth = new DateOnly(1996, 8, 20),
                Gender = "Female",
                Specialty = Specialty.Boxing,
                Address = new Address { BuildingNumber = 8, Street = "Gehan St", City = "Mansoura" }
            },
            new()
            {
                Name = "Kareem Adel",
                Email = "kareem.adel@powergym.com",
                Phone = "01233334444",
                DateOfBirth = new DateOnly(1991, 2, 10),
                Gender = "Male",
                Specialty = Specialty.CrossFit,
                Address = new Address { BuildingNumber = 22, Street = "Tahrir St", City = "Cairo" }
            },
            new()
            {
                Name = "Nourhan Samir",
                Email = "nourhan.samir@powergym.com",
                Phone = "01544445555",
                DateOfBirth = new DateOnly(1997, 11, 3),
                Gender = "Female",
                Specialty = Specialty.GeneralFitness,
                Address = new Address { BuildingNumber = 5, Street = "Canal St", City = "Mansoura" }
            }
        };

        await context.Trainers.AddRangeAsync(trainers);
        await context.SaveChangesAsync();
    }
}