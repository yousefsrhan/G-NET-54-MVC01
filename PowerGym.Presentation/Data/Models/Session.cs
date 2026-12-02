namespace PowerGym.Presentation.Data.Models;

public class Session
{
    public int Id { get; set; }
    public string Description { get; set; } = null!;
    public int Capacity { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastUpdatedAt { get; set; }

    // Foreign Keys
    public int CategoryId { get; set; }
    public int TrainerId { get; set; }

    // Navigation Properties
    public Category Category { get; set; } = null!;
    public Trainer Trainer { get; set; } = null!;
    public ICollection<MemberSession> MemberSessions { get; set; } = [];
}