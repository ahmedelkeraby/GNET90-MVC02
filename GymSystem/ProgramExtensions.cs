using System.Runtime.CompilerServices;
using GymSystem.DataSeeding;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


namespace GymSystem
{
    public static class ProgramExtensions
    {
        public static async Task MigrateAndSeedingAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbcontext = scope.ServiceProvider.GetRequiredService<GymContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var PendeingMigrations = (await dbcontext.Database.GetPendingMigrationsAsync()).ToList();
            if (PendeingMigrations.Count > 0)
            {
                logger.LogInformation($"Applying {PendeingMigrations.Count} Pending Migrations");
                await dbcontext.Database.MigrateAsync();
            }
            var FilePath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            await GymDataSeeding.SeedingAsync(dbcontext, FilePath, logger);


            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            await IdentityDataSeeding.IdentitySeedAsync(userManager, roleManager);
        }
    }
}
