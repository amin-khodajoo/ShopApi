using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.Entities;
using ShopApi.Repositories.Interfaces;

namespace ShopApi.Repositories;

public class TicketRepo : ITicketRepo
{
    private readonly AppDbContext _context;

    #region [ Ctor ]
    public TicketRepo(AppDbContext context)
    {
        _context = context;
    }
    #endregion

    #region [ GetAll ]
    public async Task<List<Ticket>> GetAllAsync(int? userId)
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
    #endregion

    #region [ GetById ]
    public async Task<Ticket?> GetByIdAsync(int id)
    {
        return await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == id);
    }
    #endregion

    #region [ Add ]
    public async Task AddAsync(Ticket ticket)
    {
        await _context.Tickets.AddAsync(ticket);
        await _context.SaveChangesAsync();
    }
    #endregion

    #region [ Update ]
    public async Task UpdateAsync(Ticket ticket)
    {
        _context.Tickets.Update(ticket);
        await _context.SaveChangesAsync();
    }
    #endregion
}