namespace SweetShop.Application.DTOs.Ticket;

public class CreateTicketDto
{
    public string Subject { get; set; } = null!;

    public string Message { get; set; } = null!;
}