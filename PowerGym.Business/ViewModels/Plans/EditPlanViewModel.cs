using System.ComponentModel.DataAnnotations;

namespace PowerGym.Business.ViewModels.Plans;

public class EditPlanViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Name { get; set; } = null!;

    [Required]
    [StringLength(200)]
    public string Description { get; set; } = null!;

    [Range(1, 365)]
    public int DurationDays { get; set; }

    [Range(0, 1000000)]
    public decimal Price { get; set; }
}
