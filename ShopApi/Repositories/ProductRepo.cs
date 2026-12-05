using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.Entities;
using ShopApi.Interfaces;

namespace ShopApi.Repositories;

public class ProductRepo : IProductRepo
{
    private readonly AppDbContext _context;

    #region [ Ctor ]
    public ProductRepo(AppDbContext context)
    {
        _context = context;
    }
    #endregion

    #region [ GetAll ] 
    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products
            .Include(p => p.Category)
            .ToListAsync();
    }
    #endregion

    #region [ GetById ]
    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);
    }
    #endregion

    #region [ Exists ]
    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Products.AnyAsync(p => p.Id == id);
    }
    #endregion

    #region [ Add ]
    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
    }
    #endregion

    #region [ Update ]
    public void Update(Product product)
    {
        _context.Products.Update(product);
    }
    #endregion

    #region [ Delete ]
    public void Delete(Product product)
    {
        _context.Products.Remove(product);
    }
    #endregion

    #region [ Save ]
    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }
    #endregion
}