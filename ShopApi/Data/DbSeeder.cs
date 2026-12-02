using Microsoft.EntityFrameworkCore;
using ShopApi.Entities;
using ShopApi.Enums;

namespace ShopApi.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Users.AnyAsync(u => u.Role == UserRole.Admin))
            return;

        var admin = new User
        {
            FullName = "Admin",
            Email = "admin@shopapi.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("1234"),
            Role = UserRole.Admin
        };

        context.Users.Add(admin);

        await context.SaveChangesAsync();
    }
}