using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SweetShop.Application.Interfaces.Repositories;
using SweetShop.Domain.Entities;
using SweetShop.Infrastructure.Persistence;

namespace SweetShop.Infrastructure.Repositories;

public class ProductRepo : IProductRepo
{
    private readonly SweetShopDbContext _context;
    private readonly ILogger<ProductRepo> _logger;

    #region [ Ctor ]
    public ProductRepo(SweetShopDbContext context, ILogger<ProductRepo> logger)
    {
        _context = context;
        _logger = logger;
    }
    #endregion

    #region [ GetAll ]
    public async Task<List<Product>> GetAllAsync()
    {
        try
        {
            return await _context.Products
                .Include(p => p.Category)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while getting all products.");
            throw;
        }
    }
    #endregion

    #region [ GetById ]
    public async Task<Product?> GetByIdAsync(int id)
    {
        try
        {
            return await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while getting product {ProductId}.", id);
            throw;
        }
    }
    #endregion

    #region [ Exists ]
    public async Task<bool> ExistsAsync(int id)
    {
        try
        {
            return await _context.Products.AnyAsync(p => p.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while checking if product {ProductId} exists.", id);
            throw;
        }
    }
    #endregion

    #region [ Add ]
    public async Task AddAsync(Product product)
    {
        try
        {
            await _context.Products.AddAsync(product);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while adding product.");
            throw;
        }
    }
    #endregion

    #region [ Update ]
    public void Update(Product product)
    {
        try
        {
            _context.Products.Update(product);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while updating product {ProductId}.", product.Id);
            throw;
        }
    }
    #endregion

    #region [ Delete ]
    public void Delete(Product product)
    {
        try
        {
            _context.Products.Remove(product);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while deleting product {ProductId}.", product.Id);
            throw;
        }
    }
    #endregion

    #region [ Save ]
    public async Task SaveAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database update error while saving product changes.");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while saving product changes.");
            throw;
        }
    }
    #endregion
}
