namespace PowerGym.DataAccess.Entities;

public class Member : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public DateOnly DateOfBirth { get; set; }
    public string Gender { get; set; } = null!;
    public string Photo { get; set; } = null!;
    public DateTime JoinDate { get; set; }
    public Address Address { get; set; } = null!;

    // Navigation Properties
    public HealthRecord HealthRecord { get; set; } = null!;
    public ICollection<Membership> Memberships { get; set; } = [];
    public ICollection<MemberSession> MemberSessions { get; set; } = [];
}
