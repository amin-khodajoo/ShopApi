using SweetShop.Domain.BaseEntities;
using SweetShop.Domain.Enums;

namespace SweetShop.Domain.Entities;

public class User : BaseEntity
{
    public string FullName { get; set; }

    public string Email { get; set; }

    public string PasswordHash { get; set; }

    public UserRole Role { get; set; }

    public ICollection<Order> Orders { get; set; }

    public ICollection<RefreshToken> RefreshTokens { get; set; }

    public ICollection<PasswordResetCode> PasswordResetCodes { get; set; }

    public ICollection<Ticket> Tickets { get; set; }
}
