namespace PowerGym.Presentation.Data.Models;

public class Membership
{
    public int Id { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastUpdatedAt { get; set; }

    // Foreign Keys
    public int MemberId { get; set; }
    public int PlanId { get; set; }

    // Navigation Properties
    public Member Member { get; set; } = null!;
    public Plan Plan { get; set; } = null!;
}