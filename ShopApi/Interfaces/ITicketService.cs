using ShopApi.DTOs.Ticket;

namespace ShopApi.Services.Interfaces;

public interface ITicketService
{
    Task<List<TicketDto>> GetAllAsync(int? userId);

    Task<TicketDto> CreateAsync(int userId, CreateTicketDto dto);

    Task<TicketDto?> ReplyAsync(int ticketId,int adminId,ReplyTicketDto dto);
}