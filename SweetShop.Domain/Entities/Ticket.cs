using SweetShop.Domain.BaseEntities;
using SweetShop.Domain.Enums;

namespace SweetShop.Domain.Entities;

public class Ticket : BaseEntity
{
    public int UserId { get; set; }

    public string Subject { get; set; }

    public string Message { get; set; }

    public string? AdminReply { get; set; }

    public DateTime? RepliedAt { get; set; }

    public int? RepliedByAdminId { get; set; }

    public TicketStatus Status { get; set; }

    public User User { get; set; }
}
