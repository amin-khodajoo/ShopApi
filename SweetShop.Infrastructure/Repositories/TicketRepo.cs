using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SweetShop.Application.Interfaces.Repositories;
using SweetShop.Domain.Entities;
using SweetShop.Infrastructure.Persistence;

namespace SweetShop.Infrastructure.Repositories;

public class TicketRepo : ITicketRepo
{
    private readonly SweetShopDbContext _context;
    private readonly ILogger<TicketRepo> _logger;

    #region [ Ctor ]
    public TicketRepo(SweetShopDbContext context, ILogger<TicketRepo> logger)
    {
        _context = context;
        _logger = logger;
    }
    #endregion

    #region [ GetAll ]
    public async Task<List<Ticket>> GetAllAsync(int? userId)
    {
        try
        {
            var query = _context.Tickets
                .Include(t => t.User)
                .AsNoTracking()
                .AsQueryable();

            if (userId.HasValue)
            {
                query = query.Where(t => t.UserId == userId.Value);
            }

            return await query
                .OrderByDescending(t => t.Id)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while getting tickets.");
            throw;
        }
    }
    #endregion

    #region [ GetById ]
    public async Task<Ticket?> GetByIdAsync(int id)
    {
        try
        {
            return await _context.Tickets
                .FirstOrDefaultAsync(t => t.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while getting ticket {TicketId}.", id);
            throw;
        }
    }
    #endregion

    #region [ Add ]
    public async Task AddAsync(Ticket ticket)
    {
        try
        {
            await _context.Tickets.AddAsync(ticket);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database update error while adding ticket.");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while adding ticket.");
            throw;
        }
    }
    #endregion

    #region [ Update ]
    public async Task UpdateAsync(Ticket ticket)
    {
        try
        {
            _context.Tickets.Update(ticket);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database update error while updating ticket {TicketId}.", ticket.Id);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while updating ticket {TicketId}.", ticket.Id);
            throw;
        }
    }
    #endregion
}
