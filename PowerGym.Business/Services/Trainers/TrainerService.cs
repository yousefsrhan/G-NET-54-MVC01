using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using PowerGym.Business.ViewModels.Trainers;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;
using PowerGym.DataAccess.Repositories;

namespace PowerGym.Business.Services.Trainers;

public class TrainerService(IGenericRepository<Trainer> repo) : ITrainerService
{
    private readonly IGenericRepository<Trainer> _repo = repo;

    public async Task<IEnumerable<TrainerIndexViewModel>> GetAllAsync()
    {
        var trainers = await _repo.GetAll();
        return trainers.Select(t => new TrainerIndexViewModel
        {
            Id = t.Id,
            Name = t.Name,
            Email = t.Email,
            Phone = t.Phone,
            Gender = t.Gender,
            Specialty = t.Specialty,
            HireDate = t.HireDate
        });
    }

    public async Task<TrainerDetailsViewModel?> GetDetailsAsync(int id)
    {
        var trainer = await _repo.GetById(id);
        if (trainer is null) return null;

        return new TrainerDetailsViewModel
        {
            Id = trainer.Id,
            Name = trainer.Name,
            Email = trainer.Email,
            Phone = trainer.Phone,
            DateOfBirth = trainer.DateOfBirth,
            Gender = trainer.Gender,
            BuildingNumber = trainer.Address.BuildingNumber,
            Street = trainer.Address.Street,
            City = trainer.Address.City,
            Specialty = trainer.Specialty,
            HireDate = trainer.HireDate,
            CreatedAt = trainer.CreatedAt,
            UpdatedAt = trainer.UpdatedAt
        };
    }

    public async Task<EditTrainerViewModel?> GetForEditAsync(int id)
    {
        var trainer = await _repo.GetById(id);
        if (trainer is null) return null;

        return new EditTrainerViewModel
        {
            Id = trainer.Id,
            Name = trainer.Name,
            Email = trainer.Email,
            Phone = trainer.Phone,
            DateOfBirth = trainer.DateOfBirth,
            Gender = trainer.Gender,
            BuildingNumber = trainer.Address.BuildingNumber,
            Street = trainer.Address.Street,
            City = trainer.Address.City,
            Specialty = trainer.Specialty
        };
    }

    public async Task<(bool Succeeded, string? Error)> CreateAsync(CreateTrainerViewModel vm)
    {
        var email = vm.Email.Trim();
        var phone = vm.Phone.Trim();
        var name = vm.Name.Trim();
        var gender = vm.Gender.Trim();
        var street = vm.Street.Trim();
        var city = vm.City.Trim();

        if (!Regex.IsMatch(phone, @"^(010|011|012|015)\d{8}$"))
            return (false, "Invalid phone number.");

        var all = await _repo.GetAll();
        if (all.Any(t => t.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            return (false, "A trainer with this email already exists.");
        if (all.Any(t => t.Phone.Equals(phone, StringComparison.OrdinalIgnoreCase)))
            return (false, "A trainer with this phone already exists.");

        var trainer = new Trainer
        {
            Name = name,
            Email = email,
            Phone = phone,
            DateOfBirth = vm.DateOfBirth.GetValueOrDefault(),
            Gender = gender,
            HireDate = DateTime.Now,
            Address = new Address
            {
                BuildingNumber = vm.BuildingNumber,
                Street = street,
                City = city
            },
            Specialty = vm.Specialty.GetValueOrDefault()
        };

        try
        {
            _repo.Add(trainer);
            await _repo.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            return (false, $"Could not save the trainer: {ex.InnerException?.Message ?? ex.Message}");
        }

        return (true, null);
    }

    public async Task<(bool Succeeded, string? Error)> UpdateAsync(EditTrainerViewModel vm)
    {
        var trainer = await _repo.GetById(vm.Id);
        if (trainer is null) return (false, "Trainer not found.");

        var email = vm.Email.Trim();
        var phone = vm.Phone.Trim();

        if (!Regex.IsMatch(phone, @"^(010|011|012|015)\d{8}$"))
            return (false, "Invalid phone number.");

        var all = await _repo.GetAll();
        if (all.Any(t => t.Id != vm.Id && t.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            return (false, "A trainer with this email already exists.");
        if (all.Any(t => t.Id != vm.Id && t.Phone.Equals(phone, StringComparison.OrdinalIgnoreCase)))
            return (false, "A trainer with this phone already exists.");

        trainer.Name = vm.Name.Trim();
        trainer.Email = email;
        trainer.Phone = phone;
        trainer.DateOfBirth = vm.DateOfBirth.GetValueOrDefault();
        trainer.Gender = vm.Gender.Trim();
        trainer.Address.BuildingNumber = vm.BuildingNumber;
        trainer.Address.Street = vm.Street.Trim();
        trainer.Address.City = vm.City.Trim();
        trainer.Specialty = vm.Specialty.GetValueOrDefault();

        try
        {
            _repo.Update(trainer);
            await _repo.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            return (false, $"Could not update the trainer: {ex.InnerException?.Message ?? ex.Message}");
        }

        return (true, null);
    }

    public async Task<(bool Succeeded, string? Error)> DeleteAsync(int id)
    {
        var trainer = await _repo.GetById(id);
        if (trainer is null) return (false, "Trainer not found.");

        try
        {
            _repo.Delete(trainer);
            await _repo.SaveChanges();
        }
        catch (InvalidOperationException ex)
        {
            return (false, ex.Message);
        }

        return (true, null);
    }
}
