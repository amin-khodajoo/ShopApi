namespace ShopApi.Entities;

public class PasswordResetCode : BaseEntity
{
    public string CodeHash { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime ExpiresAt { get; set; }

    public DateTime? UsedAt { get; set; }

    public int FailedAttempts { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;
}