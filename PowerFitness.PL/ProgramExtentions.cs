using GymSystem.DAL.Data.Contexts;
using GymSystem.DAL.Data.DataSeeds;
using GymSystem.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace PowerFitness.PL
{
    public static class ProgramExtentions
    {
        public static async Task MigrateAndSeedAsync(this WebApplication application)
        {
            using var scope = application.Services.CreateScope();
            var dbcontext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var Configurations = scope.ServiceProvider.GetRequiredService<IConfiguration>();
            var RoleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var UserManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var Pending = await dbcontext.Database.GetPendingMigrationsAsync();

            if (Pending.Any())
            {
                logger.LogInformation($"Apply {Pending.Count()} Pending Migrations...");
                await dbcontext.Database.MigrateAsync();
            }

            var SeedPath = Path.Combine(application.Environment.ContentRootPath, "wwwroot", "Files");

            await GymDataSeed.SeedAsync(dbcontext, SeedPath, logger);
            await IdentityDataSeeding.SeedAsync(RoleManager, UserManager, logger, CancellationToken.None);
        }
    }
}
