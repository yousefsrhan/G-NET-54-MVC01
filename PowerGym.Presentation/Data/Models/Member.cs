using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace PowerGym.Presentation.Data.Models;

public class Member
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public DateOnly DateOfBirth { get; set; }
    public string Gender { get; set; } = null!;
    public string Photo { get; set; } = null!;
    public DateTime JoinDate { get; set; }
    public Address Address { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime? LastUpdatedAt { get; set; }

    // Navigation Properties
    public HealthRecord HealthRecord { get; set; } = null!;
    public ICollection<Membership> Memberships { get; set; } = [];
    public ICollection<MemberSession> MemberSessions { get; set; } = [];
}