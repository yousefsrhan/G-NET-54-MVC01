namespace PowerGym.Presentation.Data.Models;

public class MemberSession
{
    public DateTime BookingDate { get; set; }
    public bool IsAttended { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastUpdatedAt { get; set; }

    // Composite PK (MemberId + SessionId)
    public int MemberId { get; set; }
    public int SessionId { get; set; }

    // Navigation Properties
    public Member Member { get; set; } = null!;
    public Session Session { get; set; } = null!;
}