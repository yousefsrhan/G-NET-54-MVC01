namespace PowerGym.DataAccess.Entities;

public class MemberSession : BaseEntity
{
    public DateTime BookingDate { get; set; }
    public bool IsAttended { get; set; }

    public int MemberId { get; set; }
    public int SessionId { get; set; }

    // Navigation Properties
    public Member Member { get; set; } = null!;
    public Session Session { get; set; } = null!;
}
