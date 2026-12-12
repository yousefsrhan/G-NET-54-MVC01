namespace PowerGym.DataAccess.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; } = null!;

    // Navigation Property
    public ICollection<Session> Sessions { get; set; } = [];
}
