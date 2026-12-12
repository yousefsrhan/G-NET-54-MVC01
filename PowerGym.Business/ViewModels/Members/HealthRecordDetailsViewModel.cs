namespace PowerGym.Business.ViewModels.Members;

public class HealthRecordDetailsViewModel
{
    public int MemberId { get; set; }
    public string MemberName { get; set; } = null!;
    public decimal Height { get; set; }
    public decimal Weight { get; set; }
    public string BloodType { get; set; } = null!;
    public string? Note { get; set; }
}
