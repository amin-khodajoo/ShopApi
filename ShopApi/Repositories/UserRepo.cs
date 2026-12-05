using Microsoft.EntityFrameworkCore;
using ShopApi.Common.Pagination;
using ShopApi.Data;
using ShopApi.DTOs.User;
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
    public async Task<PagedResult<User>> GetAllAsync(UserQueryDto query)
    {
        var users = _context.Users.AsNoTracking().AsQueryable();

        //-------------------------------------------------
        // search filter by FullName or Email    
        //-------------------------------------------------
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            users = users.Where(u =>
                u.FullName.Contains(query.Search) ||
                u.Email.Contains(query.Search));
        }

        //-------------------------------------------------
        // filter by role
        //-------------------------------------------------
        if (query.Role.HasValue)
        {
            users = users.Where(u => u.Role == query.Role.Value);
        }

        //-------------------------------------------------
        // total count
        //-------------------------------------------------
        var totalCount = await users.CountAsync();

        //-------------------------------------------------
        // pagination
        //-------------------------------------------------
        var items = await users
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return new PagedResult<User>
        {
            Items = items,
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = totalCount,
        };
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