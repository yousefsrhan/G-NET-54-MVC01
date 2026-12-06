namespace PowerGym.DataAccess.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime? LastUpdatedAt { get; set; }

    // Navigation Property
    public ICollection<Session> Sessions { get; set; } = [];
}