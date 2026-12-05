using ShopApi.Enums;

namespace ShopApi.Entities;

public class Ticket : BaseEntity
{
    public int UserId { get; set; }

    public string Subject { get; set; } = null!;

    public string Message { get; set; } = null!;

    public string? AdminReply { get; set; }

    public DateTime? RepliedAt { get; set; }

    public int? RepliedByAdminId { get; set; }

    public TicketStatus Status { get; set; } = TicketStatus.Open;

    public User User { get; set; } = null!;
}