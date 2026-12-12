namespace PowerGym.DataAccess.Entities;

public abstract class BaseEntity : IAuditable
{
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    // Soft delete: retirement of a row. Independent of any business status flag (e.g. Plan.IsActive).
    public bool IsDeleted { get; set; }

    public DateTime? DeletedAt { get; set; }
}
