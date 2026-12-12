using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using PowerGym.Business.ViewModels.Members;
using PowerGym.DataAccess.Data;
using PowerGym.DataAccess.Entities;
using PowerGym.DataAccess.Repositories;

namespace PowerGym.Business.Services.Members;

public class MemberService(IMemberRepository repo) : IMemberService
{
    private readonly IMemberRepository _repo = repo;

    public async Task<IEnumerable<MemberIndexViewModel>> GetAllAsync()
    {
        var members = await _repo.GetAll();
        return members.Select(m => new MemberIndexViewModel
        {
            Id = m.Id,
            Name = m.Name,
            Photo = m.Photo,
            Email = m.Email,
            Gender = m.Gender,
            Phone = m.Phone
        });
    }

    public async Task<MemberDetailsViewModel?> GetDetailsAsync(int id)
    {
        var member = await _repo.GetForDetails(id);
        if (member is null) return null;

        var membership = member.Memberships
            .Where(m => m.EndDate >= DateTime.Today)
            .OrderByDescending(m => m.EndDate)
            .FirstOrDefault()
            ?? member.Memberships.OrderByDescending(m => m.EndDate).FirstOrDefault();

        return new MemberDetailsViewModel
        {
            Id = member.Id,
            Name = member.Name,
            Photo = member.Photo,
            Email = member.Email,
            Phone = member.Phone,
            Gender = member.Gender,
            DateOfBirth = member.DateOfBirth,
            Address = $"{member.Address.BuildingNumber} {member.Address.Street}, {member.Address.City}",
            PlanName = membership?.Plan?.Name,
            MembershipStartDate = membership?.StartDate,
            MembershipEndDate = membership?.EndDate
        };
    }

    public async Task<EditMemberViewModel?> GetForEditAsync(int id)
    {
        var member = await _repo.GetWithHealthRecord(id);
        if (member is null) return null;

        return new EditMemberViewModel
        {
            Id = member.Id,
            Name = member.Name,
            Email = member.Email,
            Phone = member.Phone,
            DateOfBirth = member.DateOfBirth,
            Gender = member.Gender,
            Photo = member.Photo,
            BuildingNumber = member.Address.BuildingNumber,
            Street = member.Address.Street,
            City = member.Address.City,
            Height = member.HealthRecord?.Height ?? 0m,
            Weight = member.HealthRecord?.Weight ?? 0m,
            BloodType = member.HealthRecord?.BloodType ?? string.Empty,
            Note = member.HealthRecord?.Notes
        };
    }

    public async Task<HealthRecordDetailsViewModel?> GetHealthRecordAsync(int id)
    {
        var member = await _repo.GetWithHealthRecord(id);
        if (member is null || member.HealthRecord is null) return null;

        return new HealthRecordDetailsViewModel
        {
            MemberId = member.Id,
            MemberName = member.Name,
            Height = member.HealthRecord.Height,
            Weight = member.HealthRecord.Weight,
            BloodType = member.HealthRecord.BloodType,
            Note = member.HealthRecord.Notes
        };
    }

    public async Task<(bool Succeeded, string? Error)> CreateAsync(CreateMemberViewModel vm)
    {
        var member = new Member
        {
            Name = vm.Name.Trim(),
            Email = vm.Email.Trim(),
            Phone = vm.Phone.Trim(),
            DateOfBirth = vm.DateOfBirth.GetValueOrDefault(),
            Gender = vm.Gender.Trim(),
            Photo = string.IsNullOrWhiteSpace(vm.Photo) ? null : vm.Photo.Trim(),
            JoinDate = DateTime.Now,
            Address = new Address
            {
                BuildingNumber = vm.BuildingNumber,
                Street = vm.Street.Trim(),
                City = vm.City.Trim()
            },
            HealthRecord = new HealthRecord
            {
                Height = vm.Height,
                Weight = vm.Weight,
                BloodType = vm.BloodType.Trim(),
                Notes = string.IsNullOrWhiteSpace(vm.Note) ? null : vm.Note.Trim()
            }
        };

        if (!Regex.IsMatch(member.Phone, @"^(010|011|012|015)\d{8}$"))
            return (false, "Invalid phone number.");

        var all = await _repo.GetAll();
        if (all.Any(m => m.Email.Equals(member.Email, StringComparison.OrdinalIgnoreCase)))
            return (false, "A member with this email already exists.");
        if (all.Any(m => m.Phone.Equals(member.Phone, StringComparison.OrdinalIgnoreCase)))
            return (false, "A member with this phone already exists.");

        try
        {
            _repo.Add(member);
            await _repo.SaveChanges();

            // Fallback if InMemory does not propagate the shared HealthRecord PK.
            if (member.HealthRecord.Id == default)
            {
                member.HealthRecord.Id = member.Id;
                await _repo.SaveChanges();
            }
        }
        catch (DbUpdateException ex)
        {
            return (false, $"Could not save the member: {ex.InnerException?.Message ?? ex.Message}");
        }

        return (true, null);
    }

    public async Task<(bool Succeeded, string? Error)> UpdateAsync(EditMemberViewModel vm)
    {
        var member = await _repo.GetWithHealthRecord(vm.Id);
        if (member is null) return (false, "Member not found.");

        var email = vm.Email.Trim();
        var phone = vm.Phone.Trim();

        if (!Regex.IsMatch(phone, @"^(010|011|012|015)\d{8}$"))
            return (false, "Invalid phone number.");

        var all = await _repo.GetAll();
        if (all.Any(m => m.Id != vm.Id && m.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            return (false, "A member with this email already exists.");
        if (all.Any(m => m.Id != vm.Id && m.Phone.Equals(phone, StringComparison.OrdinalIgnoreCase)))
            return (false, "A member with this phone already exists.");

        member.Name = vm.Name.Trim();
        member.Email = email;
        member.Phone = phone;
        member.DateOfBirth = vm.DateOfBirth.GetValueOrDefault();
        member.Gender = vm.Gender.Trim();
        member.Photo = string.IsNullOrWhiteSpace(vm.Photo) ? null : vm.Photo.Trim();

        member.Address.BuildingNumber = vm.BuildingNumber;
        member.Address.Street = vm.Street.Trim();
        member.Address.City = vm.City.Trim();

        if (member.HealthRecord is null)
            member.HealthRecord = new HealthRecord();
        member.HealthRecord.Height = vm.Height;
        member.HealthRecord.Weight = vm.Weight;
        member.HealthRecord.BloodType = vm.BloodType.Trim();
        member.HealthRecord.Notes = string.IsNullOrWhiteSpace(vm.Note) ? null : vm.Note.Trim();

        try
        {
            _repo.Update(member);
            await _repo.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            return (false, $"Could not update the member: {ex.InnerException?.Message ?? ex.Message}");
        }

        return (true, null);
    }

    public async Task<(bool Succeeded, string? Error)> DeleteAsync(int id)
    {
        var member = await _repo.GetById(id);
        if (member is null) return (false, "Member not found.");

        try
        {
            _repo.Delete(member);
            await _repo.SaveChanges();
        }
        catch (InvalidOperationException ex)
        {
            return (false, ex.Message);
        }

        return (true, null);
    }
}
