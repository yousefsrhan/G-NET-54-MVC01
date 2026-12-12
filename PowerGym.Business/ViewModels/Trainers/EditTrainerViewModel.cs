using System.ComponentModel.DataAnnotations;
using PowerGym.DataAccess.Entities.Enums;

namespace PowerGym.Business.ViewModels.Trainers;

public class EditTrainerViewModel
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
    [EnumDataType(typeof(Specialty))]
    public Specialty? Specialty { get; set; }
}
