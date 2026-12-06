using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SweetShop.Application.Common.Pagination;
using SweetShop.Application.DTOs.User;
using SweetShop.Application.Interfaces.Repositories;
using SweetShop.Domain.Entities;
using SweetShop.Infrastructure.Persistence;

namespace SweetShop.Infrastructure.Repositories;

public class UserRepo : IUserRepo
{
    private readonly SweetShopDbContext _context;
    private readonly ILogger<UserRepo> _logger;

    #region [ Ctor ]
    public UserRepo(SweetShopDbContext context, ILogger<UserRepo> logger)
    {
        _context = context;
        _logger = logger;
    }
    #endregion

    #region [ GetAll ]
    public async Task<PagedResult<User>> GetAllAsync(UserQueryDto query)
    {
        try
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
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while getting users.");
            throw;
        }
    }
    #endregion

    #region [ GetById ]
    public async Task<User?> GetByIdAsync(int id)
    {
        try
        {
            return await _context.Users.FindAsync(id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while getting user {UserId}.", id);
            throw;
        }
    }
    #endregion

    #region [ EmailExists ]
    public async Task<bool> EmailExistsAsync(string email)
    {
        try
        {
            return await _context.Users
                .AnyAsync(u => u.Email == email);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while checking if email exists.");
            throw;
        }
    }
    #endregion

    #region [ Update ]
    public void Update(User user)
    {
        try
        {
            _context.Users.Update(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while updating user {UserId}.", user.Id);
            throw;
        }
    }
    #endregion

    #region [ Delete ]
    public void Delete(User user)
    {
        try
        {
            _context.Users.Remove(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while deleting user {UserId}.", user.Id);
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
            _logger.LogError(ex, "Database update error while saving user changes.");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while saving user changes.");
            throw;
        }
    }
    #endregion
}
