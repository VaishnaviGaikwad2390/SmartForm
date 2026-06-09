using SmartForm.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace SmartForm.Infrastructure.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(SmartFormDbContext context, ILogger logger)
    {
        await context.Database.MigrateAsync();

        if (!await context.Users.AnyAsync())
        {
            context.Users.Add(new AppUser
            {
                Username = "demo",
                Email = "demo@dynamicform.local",
                Role = "User",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Demo@123")
            });
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded demo user (demo / Demo@123).");
        }
    }
}
