namespace ShopApi.Entities;

public class RefreshToken : BaseEntity
{
    public string TokenHash { get; set; } = null!;

    public DateTime ExpiresAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? RevokedAt { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public bool IsActive =>
        RevokedAt == null && DateTime.UtcNow < ExpiresAt;
}