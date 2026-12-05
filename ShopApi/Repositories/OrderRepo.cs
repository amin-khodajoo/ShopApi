using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.Entities;
using ShopApi.Interfaces;

namespace ShopApi.Repositories;

public class OrderRepo : IOrderRepo
{
    private readonly AppDbContext _context;

    #region [ Ctor ]
    public OrderRepo(AppDbContext context)
    {
        _context = context;
    }
    #endregion

    #region [ GetAll ]
    public async Task<List<Order>> GetAllAsync()
    {
        return await _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems)
            .ThenInclude(i => i.Product)
            .ToListAsync();
    }
    #endregion

    #region [ GetByUserId ]
    public async Task<List<Order>> GetByUserIdAsync(int userId)
    {
        return await _context.Orders
            .Where(o => o.UserId == userId)
            .Include(o => o.User)
            .Include(o => o.OrderItems)
            .ThenInclude(i => i.Product)
            .ToListAsync();
    }
    #endregion

    #region [ GetById ]
    public async Task<Order?> GetByIdAsync(int id)
    {
        return await _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id);
    }
    #endregion

    #region [ GetByIdAndUserId ]
    public async Task<Order?> GetByIdAndUserIdAsync(int id, int userId)
    {
        return await _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);
    }
    #endregion

    #region [ Add, Update, Delete, Save ]
    public async Task AddAsync(Order order)
    {
        await _context.Orders.AddAsync(order);
    }

    public void Update(Order order)
    {
        _context.Orders.Update(order);
    }

    public void Delete(Order order)
    {
        _context.Orders.Remove(order);
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }
    #endregion
}