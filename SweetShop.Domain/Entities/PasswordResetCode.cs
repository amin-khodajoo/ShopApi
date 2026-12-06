using SweetShop.Domain.BaseEntities;

namespace SweetShop.Domain.Entities;

public class PasswordResetCode : BaseEntity
{
    public string CodeHash { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime ExpiresAt { get; set; }

    public DateTime? UsedAt { get; set; }

    public int FailedAttempts { get; set; }

    public int UserId { get; set; }

    public User User { get; set; }
}
