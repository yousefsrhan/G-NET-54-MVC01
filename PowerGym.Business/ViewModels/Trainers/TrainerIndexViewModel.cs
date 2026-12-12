using PowerGym.DataAccess.Entities.Enums;

namespace PowerGym.Business.ViewModels.Trainers;

public class TrainerIndexViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Gender { get; set; } = null!;
    public Specialty Specialty { get; set; }
    public DateTime HireDate { get; set; }
}
