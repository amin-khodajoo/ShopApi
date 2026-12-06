using SweetShop.Application.Common;
using SweetShop.Application.DTOs.Ticket;
using SweetShop.Application.Interfaces.Repositories;
using SweetShop.Application.Interfaces.Services;
using SweetShop.Domain.Entities;
using SweetShop.Domain.Enums;

namespace SweetShop.Application.Services;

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
    public async Task<ServiceResult<List<TicketDto>>> GetAllAsync(int? userId)
    {
        var tickets = await _repository.GetAllAsync(userId);

        var dtos = tickets.Select(t => new TicketDto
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

        return ServiceResult<List<TicketDto>>.Ok(dtos);
    }
    #endregion

    #region [ Create ]
    public async Task<ServiceResult<TicketDto>> CreateAsync(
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

        return ServiceResult<TicketDto>.Created(new TicketDto
        {
            Id = ticket.Id,
            UserId = ticket.UserId,
            Subject = ticket.Subject,
            Message = ticket.Message,
            Status = ticket.Status
        });
    }
    #endregion

    #region [ Reply ]
    public async Task<ServiceResult<TicketDto>> ReplyAsync(
        int ticketId,
        int adminId,
        ReplyTicketDto dto)
    {
        var ticket = await _repository.GetByIdAsync(ticketId);

        if (ticket == null)
            return ServiceResult<TicketDto>.NotFound("Ticket not found.");

        if (ticket.Status == TicketStatus.Closed)
            return ServiceResult<TicketDto>.BadRequest(
                "This ticket is closed.");

        ticket.AdminReply = dto.AdminReply;
        ticket.RepliedAt = DateTime.UtcNow;
        ticket.RepliedByAdminId = adminId;
        ticket.Status = TicketStatus.Answered;

        await _repository.UpdateAsync(ticket);

        return ServiceResult<TicketDto>.Ok(new TicketDto
        {
            Id = ticket.Id,
            UserId = ticket.UserId,
            Subject = ticket.Subject,
            Message = ticket.Message,
            AdminReply = ticket.AdminReply,
            RepliedByAdminId = ticket.RepliedByAdminId,
            RepliedAt = ticket.RepliedAt,
            Status = ticket.Status
        });
    }

    #endregion
}
