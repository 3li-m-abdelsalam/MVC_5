using MVC_Assignment.Contexts;
using MVC_Assignment.Entities;
using System.Text.Json;

namespace MVC_Assignment.DataSeeding
{
    public class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext dbContext, string SeedFolderPath, CancellationToken ct = default)
        {
            try
            {
                if (!dbContext.Plans.Any())
                {
                    var plans = LoadDataFromJsonFile<Plan>(SeedFolderPath, "Plans.json");

                    dbContext.Plans.AddRange(plans);
                    await dbContext.SaveChangesAsync(ct);
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private static IEnumerable<T> LoadDataFromJsonFile<T>(string FilePath, string FileName)
        {
            var fullPath = Path.Combine(FilePath, FileName);
            if (File.Exists(fullPath))
            {
                var jsonData = File.ReadAllText(fullPath);
                return JsonSerializer.Deserialize<IEnumerable<T>>(jsonData) ?? Enumerable.Empty<T>();
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
            }
            else
            {
                throw new FileNotFoundException($"File not found: {fullPath}");
            }
        }
    }
}
