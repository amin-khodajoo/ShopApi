using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SweetShop.Application.Interfaces.Repositories;
using SweetShop.Domain.Entities;
using SweetShop.Infrastructure.Persistence;

namespace SweetShop.Infrastructure.Repositories;

public class CategoryRepo : ICategoryRepo
{
    private readonly SweetShopDbContext _context;
    private readonly ILogger<CategoryRepo> _logger;

    #region [ Ctor ]
    public CategoryRepo(SweetShopDbContext context, ILogger<CategoryRepo> logger)
    {
        _context = context;
        _logger = logger;
    }
    #endregion

    #region [ GetAll ]
    public async Task<List<Category>> GetAllAsync()
    {
        try
        {
            return await _context.Categories
                .Include(c => c.Products)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while getting all categories.");
            throw;
        }
    }
    #endregion

    #region [ GetById ]
    public async Task<Category?> GetByIdAsync(int id)
    {
        try
        {
            return await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while getting category {CategoryId}.", id);
            throw;
        }
    }
    #endregion

    #region [ Add ]
    public async Task AddAsync(Category category)
    {
        try
        {
            await _context.Categories.AddAsync(category);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while adding category.");
            throw;
        }
    }
    #endregion

    #region [ Update ]
    public void Update(Category category)
    {
        try
        {
            _context.Categories.Update(category);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while updating category {CategoryId}.", category.Id);
            throw;
        }
    }
    #endregion

    #region [ Delete ]
    public void Delete(Category category)
    {
        try
        {
            _context.Categories.Remove(category);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while deleting category {CategoryId}.", category.Id);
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
            _logger.LogError(ex, "Database update error while saving category changes.");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while saving category changes.");
            throw;
        }
    }
    #endregion
}
