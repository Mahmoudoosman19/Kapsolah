using Kapsolah.Core.Model.Product;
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
            if(_dbContext.productsBrands.Count() == 0)
            {
                var brandData = File.ReadAllText("../Kapsolah.Repository/Data/DataSeed/brands.json");
                var brands = JsonSerializer.Deserialize<List<ProductBrand>>(brandData);
                if(brands?.Count() > 0)
                {
                    foreach( var brand in brands)
                    {
                        _dbContext.Set<ProductBrand>().Add(brand);
                    }
                    await _dbContext.SaveChangesAsync();
                }
            }

            if(_dbContext.productsCategories.Count() == 0)
            {
                var categoriesData = File.ReadAllText("../Kapsolah.Repository/Data/DataSeed/categories.json");
                var categories = JsonSerializer.Deserialize<List<ProductCategory>>(categoriesData);
                if (categories?.Count() > 0)
                {
                    foreach ( var category in categories)
                    {
                        _dbContext.Set<ProductCategory>().Add(category);
                    }
                    await _dbContext.SaveChangesAsync();
                }
            }

            if ( _dbContext.products.Count() == 0)
            {
                var medicationsData = File.ReadAllText("../Kapsolah.Repository/Data/DataSeed/medications.json");
                var medications = JsonSerializer.Deserialize<List<Product>>(medicationsData);

                if(medications?.Count() > 0)
                {
                    foreach(var medic in medications)
                    {
                        _dbContext.Set<Product>().Add(medic);
                    }
                    await _dbContext.SaveChangesAsync();
                }
            }
        }
    }
}
