using SweetShop.Domain.BaseEntities;

namespace SweetShop.Domain.Entities;

public class RefreshToken : BaseEntity
{
    public string TokenHash { get; set; }

    public DateTime ExpiresAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? RevokedAt { get; set; }

    public int UserId { get; set; }

    public User User { get; set; }

    public bool IsActive =>
        RevokedAt == null && DateTime.UtcNow < ExpiresAt;
}
