using ShopApi.DTOs.Ticket;
using ShopApi.Entities;
using ShopApi.Enums;
using ShopApi.Repositories.Interfaces;
using ShopApi.Services.Interfaces;

namespace ShopApi.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepo _repository;

    #region [ Ctor ]
    public TicketService(ITicketRepo repository)
    {
        _repository = repository;
    }
    #endregion

    #region [ GetAll ]
    public async Task<List<TicketDto>> GetAllAsync(int? userId)
    {
        var tickets = await _repository.GetAllAsync(userId);

        return tickets.Select(t => new TicketDto
        {
            Id = t.Id,
            UserId = t.UserId,
            UserFullName = t.User.FullName,
            Subject = t.Subject,
            Message = t.Message,
            AdminReply = t.AdminReply,
            RepliedByAdminId = t.RepliedByAdminId,
            RepliedAt = t.RepliedAt,
            Status = t.Status
        }).ToList();
    }
    #endregion

    #region [ Create ]
    public async Task<TicketDto> CreateAsync(
        int userId,
        CreateTicketDto dto)
    {
        var ticket = new Ticket
        {
            UserId = userId,
            Subject = dto.Subject,
            Message = dto.Message,
            Status = TicketStatus.Open
        };

        await _repository.AddAsync(ticket);

        return new TicketDto
        {
            Id = ticket.Id,
            UserId = ticket.UserId,
            Subject = ticket.Subject,
            Message = ticket.Message,
            Status = ticket.Status
        };
    }
    #endregion

    #region [ Reply ]
    public async Task<TicketDto?> ReplyAsync(
        int ticketId,
        int adminId,
        ReplyTicketDto dto)
    {
        var ticket = await _repository.GetByIdAsync(ticketId);

        if (ticket == null)
            return null;

        if (ticket.Status == TicketStatus.Closed)
            throw new InvalidOperationException(
                "This ticket is closed.");

        ticket.AdminReply = dto.AdminReply;
        ticket.RepliedAt = DateTime.UtcNow;
        ticket.RepliedByAdminId = adminId;
        ticket.Status = TicketStatus.Answered;

        await _repository.UpdateAsync(ticket);

        return new TicketDto
        {
            Id = ticket.Id,
            UserId = ticket.UserId,
            Subject = ticket.Subject,
            Message = ticket.Message,
            AdminReply = ticket.AdminReply,
            RepliedByAdminId = ticket.RepliedByAdminId,
            RepliedAt = ticket.RepliedAt,
            Status = ticket.Status
        };
    }

    #endregion
}