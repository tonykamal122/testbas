using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using GymMangementDAL.Data.Contexts;
using GymMangementDAL.Entities;

namespace GymMangementDAL.Data.DataSeed
{
    public static class GymDbContextSeeding
    {
        public static bool SeedData(GymDbContext dbContext)
        {
            try
            {
                var HasPlans = dbContext.Plans.Any();
                var HasCateogris = dbContext.Categories.Any();
                if (HasPlans || HasCateogris) return false;
                if (!HasPlans)
                {
                    var Plans = LoadDataFromJsonFile<Plan>("plans.json");
                    if (Plans.Any()) dbContext.AddRange(Plans);
                }
                if (!HasCateogris)
                {
                    var Categories = LoadDataFromJsonFile<Plan>("categories.json");
                    if (Categories.Any()) dbContext.AddRange(Categories);
                }
                return dbContext.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Seeding Faile :{ex}");
                return false;
            }
        }
        private static List<T> LoadDataFromJsonFile<T>(string FileName)
        {
            ///Users/macbook/GymMangementSystem/GymMangementSystemPL/wwwroot/Files/categories.json
            var FilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Files", FileName);
            if (File.Exists(FilePath)) throw new FileNotFoundException();

            string Data = File.ReadAllText(FilePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<List<T>>(Data, options) ?? new List<T>();
        }
    }
}