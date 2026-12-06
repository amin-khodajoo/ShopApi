using SweetShop.Domain.Enums;

namespace SweetShop.Application.DTOs.Ticket;

public class TicketDto
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string UserFullName { get; set; } = null!;

    public string Subject { get; set; } = null!;

    public string Message { get; set; } = null!;

    public string? AdminReply { get; set; }

    public int? RepliedByAdminId { get; set; }

    public DateTime? RepliedAt { get; set; }

    public TicketStatus Status { get; set; }
}