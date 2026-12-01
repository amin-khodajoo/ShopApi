using Microsoft.EntityFrameworkCore;
using ShopApi.Entities;
namespace ShopApi.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Users.AnyAsync(u => u.Role == "admin"))
            return;

        var admin = new User
        {
            FullName = "Admin",
            Email = "admin@shopapi.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("1234"),
            Role = "admin"
        };

        context.Users.Add(admin);

        await context.SaveChangesAsync();
    }
}