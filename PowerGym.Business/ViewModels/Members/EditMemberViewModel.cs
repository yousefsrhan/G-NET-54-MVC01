using System.ComponentModel.DataAnnotations;

namespace PowerGym.Business.ViewModels.Members;

public class EditMemberViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Name { get; set; } = null!;

    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = null!;

    [Required]
    [RegularExpression(@"^(010|011|012|015)\d{8}$")]
    public string Phone { get; set; } = null!;

    [Required]
    public DateOnly? DateOfBirth { get; set; }

    [Required]
    [RegularExpression("^(Male|Female)$")]
    public string Gender { get; set; } = null!;

    public string? Photo { get; set; }

    [Required]
    [Range(1, 9999)]
    public int BuildingNumber { get; set; }

    [Required]
    [StringLength(30)]
    public string Street { get; set; } = null!;

    [Required]
    [StringLength(30)]
    public string City { get; set; } = null!;

    [Required]
    [Range(30, 300)]
    public decimal Height { get; set; }

    [Required]
    [Range(1, 500)]
    public decimal Weight { get; set; }

    [Required]
    [RegularExpression("^(A|B|AB|O)[+-]$")]
    public string BloodType { get; set; } = null!;

    [StringLength(500)]
    public string? Note { get; set; }
}
