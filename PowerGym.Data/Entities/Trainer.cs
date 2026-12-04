using PowerGym.DataAccess.Entities.Enums;

namespace PowerGym.DataAccess.Entities;

public class Trainer
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public DateOnly DateOfBirth { get; set; }
    public string Gender { get; set; } = null!;
    public Address Address { get; set; } = null!;
    public Specialty Specialty { get; set; }
    public DateTime HireDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastUpdatedAt { get; set; }

    public ICollection<Session> Sessions { get; set; } = [];
}