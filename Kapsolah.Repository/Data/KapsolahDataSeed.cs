using Kapsolah.Core.Model.Medication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Kapsolah.Repository.Data
{
    public class KapsolahDataSeed
    {
        public static async Task SeedAsync(KapsolahContext _dbContext)
        {
            if(_dbContext.medicationsBrands.Count() == 0)
            {
                var brandData = File.ReadAllText("../Kapsolah.Repository/Data/DataSeed/brands.json");
                var brands = JsonSerializer.Deserialize<List<MedicationBrand>>(brandData);
                if(brands?.Count() > 0)
                {
                    foreach( var brand in brands)
                    {
                        _dbContext.Set<MedicationBrand>().Add(brand);
                    }
                    await _dbContext.SaveChangesAsync();
                }
            }

            if(_dbContext.medicationsCategories.Count() == 0)
            {
                var categoriesData = File.ReadAllText("../Kapsolah.Repository/Data/DataSeed/categories.json");
                var categories = JsonSerializer.Deserialize<List<MedicationCategory>>(categoriesData);
                if (categories?.Count() > 0)
                {
                    foreach ( var category in categories)
                    {
                        _dbContext.Set<MedicationCategory>().Add(category);
                    }
                    await _dbContext.SaveChangesAsync();
                }
            }

            if ( _dbContext.medications.Count() == 0)
            {
                var medicationsData = File.ReadAllText("../Kapsolah.Repository/Data/DataSeed/medications.json");
                var medications = JsonSerializer.Deserialize<List<Medication>>(medicationsData);

                if(medications?.Count() > 0)
                {
                    foreach(var medic in medications)
                    {
                        _dbContext.Set<Medication>().Add(medic);
                    }
                    await _dbContext.SaveChangesAsync();
                }
            }
        }
    }
}
