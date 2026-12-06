using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SweetShop.Application.Interfaces.Repositories;
using SweetShop.Domain.Entities;
using SweetShop.Infrastructure.Persistence;

namespace SweetShop.Infrastructure.Repositories;

public class OrderRepo : IOrderRepo
{
    private readonly SweetShopDbContext _context;
    private readonly ILogger<OrderRepo> _logger;

    #region [ Ctor ]
    public OrderRepo(SweetShopDbContext context, ILogger<OrderRepo> logger)
    {
        _context = context;
        _logger = logger;
    }
    #endregion

    #region [ GetAll ]
    public async Task<List<Order>> GetAllAsync()
    {
        try
        {
            return await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while getting all orders.");
            throw;
        }
    }
    #endregion

    #region [ GetByUserId ]
    public async Task<List<Order>> GetByUserIdAsync(int userId)
    {
        try
        {
            return await _context.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while getting orders for user {UserId}.", userId);
            throw;
        }
    }
    #endregion

    #region [ GetById ]
    public async Task<Order?> GetByIdAsync(int id)
    {
        try
        {
            return await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while getting order {OrderId}.", id);
            throw;
        }
    }
    #endregion

    #region [ GetByIdAndUserId ]
    public async Task<Order?> GetByIdAndUserIdAsync(int id, int userId)
    {
        try
        {
            return await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while getting order {OrderId} for user {UserId}.", id, userId);
            throw;
        }
    }
    #endregion

    #region [ Add, Update, Delete, Save ]
    public async Task AddAsync(Order order)
    {
        try
        {
            await _context.Orders.AddAsync(order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while adding order.");
            throw;
        }
    }

    public void Update(Order order)
    {
        try
        {
            _context.Orders.Update(order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while updating order {OrderId}.", order.Id);
            throw;
        }
    }

    public void Delete(Order order)
    {
        try
        {
            _context.Orders.Remove(order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while deleting order {OrderId}.", order.Id);
            throw;
        }
    }

    public async Task SaveAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database update error while saving order changes.");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while saving order changes.");
            throw;
        }
    }
    #endregion
}
