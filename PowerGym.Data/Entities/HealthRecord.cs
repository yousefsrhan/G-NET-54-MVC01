namespace PowerGym.DataAccess.Entities;

public class HealthRecord : BaseEntity
{
    public decimal Height { get; set; }
    public decimal Weight { get; set; }
    public string BloodType { get; set; } = null!;
    public string? Notes { get; set; }

    // Navigation Property
    public Member Member { get; set; } = null!;
}
