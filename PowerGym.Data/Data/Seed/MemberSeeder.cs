using Microsoft.EntityFrameworkCore;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;

namespace PowerGym.DataAccess.Data.Seed;

public static class MemberSeeder
{
    public static async Task SeedAsync(PowerGymDbContext context)
    {
        if (await context.Members.IgnoreQueryFilters().AnyAsync()) return;

        var members = new List<Member>
        {
            new()
            {
                Name = "Yousef Sarhan",
                Email = "yousef.sarhan@gmail.com",
                Phone = "01099887766",
                DateOfBirth = new DateOnly(2005, 11, 27),
                Gender = "Male",
                Photo = "MaleProfileDefault.jpg",
                Address = new Address { BuildingNumber = 10, Street = "Al-Mashaya", City = "Mansoura" },
                HealthRecord = new HealthRecord
                {
                    Height = 172.00m,
                    Weight = 80.00m,
                    BloodType = "O+",
                    Notes = "Focusing on strength & hypertrophy"
                }
            },
            new()
            {
                Name = "Sama Youssef",
                Email = "sama.youssef@gmail.com",
                Phone = "01188776655",
                DateOfBirth = new DateOnly(2001, 4, 15),
                Gender = "Female",
                Photo = "FemaleProfileDefault.jpg",
                Address = new Address { BuildingNumber = 3, Street = "Toriel", City = "Mansoura" },
                HealthRecord = new HealthRecord
                {
                    Height = 165.50m,
                    Weight = 60.00m,
                    BloodType = "A+",
                    Notes = "No injuries, interested in Yoga & Cardio"
                }
            },
            new()
            {
                Name = "Salma Mahmoud",
                Email = "salma.mahmoud@gmail.com",
                Phone = "01277665544",
                DateOfBirth = new DateOnly(1999, 9, 9),
                Gender = "Female",
                Photo = "FemaleProfileDefault.jpg",
                Address = new Address { BuildingNumber = 19, Street = "Nasr City", City = "Cairo" },
                HealthRecord = new HealthRecord
                {
                    Height = 168.00m,
                    Weight = 64.50m,
                    BloodType = "B+",
                    Notes = "Mild lower back sensitivity"
                }
            },
            new()
            {
                Name = "Ahmed Hassan",
                Email = "ahmed.hassan@gmail.com",
                Phone = "01566554433",
                DateOfBirth = new DateOnly(1998, 1, 22),
                Gender = "Male",
                Photo = "MaleProfileDefault.jpg",
                Address = new Address { BuildingNumber = 7, Street = "Suez Canal St", City = "Mansoura" },
                HealthRecord = new HealthRecord
                {
                    Height = 180.00m,
                    Weight = 85.00m,
                    BloodType = "AB+",
                    Notes = "Cleared for high-intensity CrossFit"
                }
            }
        };

        await context.Members.AddRangeAsync(members);
        await context.SaveChangesAsync();
    }
}