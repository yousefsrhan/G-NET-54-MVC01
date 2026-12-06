using System.ComponentModel.DataAnnotations;

namespace PowerGym.Presentation.Models.Plans;

public class PlanEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Plan name is required.")]
    [StringLength(50, ErrorMessage = "Plan name cannot exceed 50 characters.")]
    [Display(Name = "Plan name")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Description is required.")]
    [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters.")]
    public string Description { get; set; } = null!;

    [Display(Name = "Duration (days)")]
    [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days.")]
    public int DurationDays { get; set; }

    [Range(typeof(decimal), "0.01", "99999999.99", ErrorMessage = "Price must be greater than zero.")]
    [DataType(DataType.Currency)]
    public decimal Price { get; set; }

    public bool IsActive { get; set; }
}
