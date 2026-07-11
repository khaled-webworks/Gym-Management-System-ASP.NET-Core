using GymSystem.DAL.Data.Contexts;
using GymSystem.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace GymSystem.DAL.Data.DataSeeds
{
    public static class GymDataSeed
    {
        public static async Task SeedAsync(GymDbContext dbContext, string SeedFilesPath, ILogger logger, CancellationToken ct = default)
        {
            try
            {
               
                if (!await dbContext.Plans.AnyAsync(ct))
                {
                    var plans = LoadDataFromJsonFile<Plan>("plans.json", SeedFilesPath);

                    if (plans.Count > 0)
                    {
                        dbContext.Plans.AddRange(plans);
                        logger.LogInformation($"Seeded {plans.Count} Plans.");
                    }
                }

                if (dbContext.ChangeTracker.HasChanges())
                    await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Gym Data Seed Failed");
                throw;
            }
        }

        private static List<T> LoadDataFromJsonFile<T>(string FileName, string FolderPath)
        {
            var FilePath = Path.Combine(FolderPath, FileName);

            if (!File.Exists(FilePath))
                throw new FileNotFoundException($"Seed Data File Not Found {FilePath}");
            var Data = File.ReadAllText(FilePath);

            var Options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };
            Options.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<T>>(Data, Options) ?? [];
        }
    }
}
