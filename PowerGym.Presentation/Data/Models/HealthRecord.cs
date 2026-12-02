namespace PowerGym.Presentation.Data.Models;

public class HealthRecord
{
    public int Id { get; set; }
    public decimal Height { get; set; }
    public decimal Weight { get; set; }
    public string BloodType { get; set; } = null!;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastUpdatedAt { get; set; }

    // Navigation Property
    public Member Member { get; set; } = null!;
}