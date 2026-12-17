using Microsoft.EntityFrameworkCore;
using MVC_Assignment.Contexts;
using MVC_Assignment.DataSeeding;

namespace MVC_Assignment
{
    public static class ProgramExtention
    {
        public static async Task<WebApplication> MigrationAndSeedDatabaseAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();

            var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();
            if (pendingMigrations.Any())
            {
                await dbContext.Database.MigrateAsync();
            }

            var folderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");

            await GymDataSeeding.SeedAsync(dbContext, folderPath);
            return app;
        }
    }
}
