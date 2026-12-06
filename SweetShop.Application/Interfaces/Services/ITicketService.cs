using SweetShop.Application.Common;
using SweetShop.Application.DTOs.Ticket;

namespace SweetShop.Application.Interfaces.Services;

public interface ITicketService
{
    Task<ServiceResult<List<TicketDto>>> GetAllAsync(int? userId);

    Task<ServiceResult<TicketDto>> CreateAsync(int userId, CreateTicketDto dto);

    Task<ServiceResult<TicketDto>> ReplyAsync(int ticketId, int adminId, ReplyTicketDto dto);
}
