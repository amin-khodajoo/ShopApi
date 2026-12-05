using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.Entities;
using ShopApi.Interfaces;

namespace ShopApi.Repositories;

public class CategoryRepo : ICategoryRepo
{
    private readonly AppDbContext _context;

    #region [ Ctor ]
    public CategoryRepo(AppDbContext context)
    {
        _context = context;
    }
    #endregion

    #region [ GetAll ]
    public async Task<List<Category>> GetAllAsync()
    {
        return await _context.Categories
            .Include(c => c.Products)
            .ToListAsync();
    }
    #endregion

    #region [ GetById ]
    public async Task<Category?> GetByIdAsync(int id)
    {
        return await _context.Categories
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.Id == id);
    }
    #endregion

    #region [ Add ]
    public async Task AddAsync(Category category)
    {
        await _context.Categories.AddAsync(category);
    }
    #endregion

    #region [ Update ]
    public void Update(Category category)
    {
        _context.Categories.Update(category);
    }
    #endregion

    #region [ Delete ]
    public void Delete(Category category)
    {
        _context.Categories.Remove(category);
    }
    #endregion

    #region [ Save ]
    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }
    #endregion
}