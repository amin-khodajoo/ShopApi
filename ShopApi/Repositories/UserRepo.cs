using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.Entities;
using ShopApi.Interfaces;

namespace ShopApi.Repositories;

public class UserRepo : IUserRepo
{
    private readonly AppDbContext _context;

    #region [ Ctor ]
    public UserRepo(AppDbContext context)
    {
        _context = context;
    }
    #endregion

    #region [ GetAll ]
    public async Task<List<User>> GetAllAsync()
    {
        return await _context.Users.ToListAsync();
    }
    #endregion

    #region [ GetById ]
    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users.FindAsync(id);
    }
    #endregion
    
    #region [ EmailExists ]
    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _context.Users
            .AnyAsync(u => u.Email == email);
    }
    #endregion

    #region [ Update ]
    public void Update(User user)
    {
        _context.Users.Update(user);
    }
    #endregion

    #region [ Delete ]
    public void Delete(User user)
    {
        _context.Users.Remove(user);
    }
    #endregion

    #region [ Save ]
    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }
    #endregion
}