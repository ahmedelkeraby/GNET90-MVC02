using GymSystem.Entites;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;


namespace GymSystem.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedingAsync(GymContext dbcontext,string SeedFilePath ,ILogger logger ,CancellationToken ct = default)
        {
             try
             {

                if (!await dbcontext.Plans.AnyAsync(ct))
                  {
                     var plans = await LoadDataFromJsonFile<Plan>("Plans.json", SeedFilePath);
                        if (plans.Count > 0)
                        {
                            dbcontext.Plans.AddRange(plans);
                        logger.LogInformation($"seeding {plans.Count} plans");
    
                        }

                   }
            
                
                    if(dbcontext.ChangeTracker.HasChanges())
                    { 
                        await dbcontext.SaveChangesAsync(ct);
                    }
                }
             catch(Exception ex)
                {
                logger.LogError(ex, "Gym data seeing Failed");
                }


        }

        

        private static async Task<List<T>> LoadDataFromJsonFile<T>(string FileName, string FilePath)
        { 
            var FullPath = Path.Combine(FilePath, FileName);
            if(!File.Exists(FullPath))
            {
                throw new FileNotFoundException($"The file '{FullPath}' was not found.");
            }
            var data = await File.ReadAllTextAsync(FullPath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new JsonStringEnumConverter());
            
            return JsonSerializer.Deserialize<List<T>>(data, options);
        }
    }
}
