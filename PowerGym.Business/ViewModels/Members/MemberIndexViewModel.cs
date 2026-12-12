namespace PowerGym.Business.ViewModels.Members;

public class MemberIndexViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Photo { get; set; }
    public string Email { get; set; } = null!;
    public string Gender { get; set; } = null!;
    public string Phone { get; set; } = null!;
}
