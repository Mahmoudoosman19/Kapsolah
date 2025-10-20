using Kapsolah.Core.Model.Product;
using Kapsolah.Core.Specifications.ProductSpecifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kapsolah.Core.IService
{
    public interface IProductService
    {
        Task<IReadOnlyList<Product>> GetAllProductAsync(ProductSpecificationsParams specParams);
        Task<Product?> GetProductAsync(int productId);
        Task<int> GetCountAsync(ProductSpecificationsParams specParams);
        Task<IReadOnlyList<ProductBrand>> GetBrandsAsync();
        Task<IReadOnlyList<ProductCategory>> GetCategoriesAsync();
    }
}
