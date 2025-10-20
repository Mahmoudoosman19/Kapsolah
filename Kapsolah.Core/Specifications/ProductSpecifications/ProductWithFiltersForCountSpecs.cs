using Kapsolah.Core.Model.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kapsolah.Core.Specifications.ProductSpecifications
{
    public class ProductWithFiltersForCountSpecs : BaseSpecifications<Product>
    {
        public ProductWithFiltersForCountSpecs(ProductSpecificationsParams medParams)
            : base(m =>
                (string.IsNullOrEmpty(medParams.Search) || m.Name.ToLower().Contains(medParams.Search)) &&
                (!medParams.BrandId.HasValue || m.BrandId == medParams.BrandId) &&
                (!medParams.CategoryId.HasValue || m.CategoryId == medParams.CategoryId)
            )
        { 

        }
    }
}
