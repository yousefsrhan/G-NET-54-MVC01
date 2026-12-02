using static System.Collections.Specialized.BitVector32;

namespace PowerGym.Presentation.Data.Models;

public class Category
{
    public int Id { get; set; }
    public string CategoryName { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime? LastUpdatedAt { get; set; }

    // Navigation Property
    public ICollection<Session> Sessions { get; set; } = [];
}