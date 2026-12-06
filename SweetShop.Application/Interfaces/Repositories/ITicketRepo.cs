using SweetShop.Domain.Entities;

namespace SweetShop.Application.Interfaces.Repositories;

public interface ITicketRepo
{
    Task<List<Ticket>> GetAllAsync(int? userId);

    Task<Ticket?> GetByIdAsync(int id);

    Task AddAsync(Ticket ticket);

    Task UpdateAsync(Ticket ticket);
}
