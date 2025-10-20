
using Kapsolah.Core.Model.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kapsolah.Core.Specifications.ProductSpecifications
{
    public class ProductWithBrandAndCategorySpecs : BaseSpecifications<Product>
    {
        public ProductWithBrandAndCategorySpecs(ProductSpecificationsParams productParams) 
            : base(m=>
                (string.IsNullOrEmpty(productParams.Search) || m.Name.ToLower().Contains(productParams.Search)) &&
                (!productParams.BrandId.HasValue    || m.BrandId == productParams.BrandId) &&
                (!productParams.CategoryId.HasValue || m.CategoryId == productParams.CategoryId)
            )
        {
            Includes.Add(m => m.Brand);
            Includes.Add(m => m.Category);

            #region Sorting
            if (!string.IsNullOrEmpty(productParams.Sort))
            {
                switch (productParams.Sort)
                {
                    case "price":
                        AddOrderBy(m => m.Price);
                        break;
                    case "priceDesc":
                        AddOrderByDesc(m => m.Price);
                        break;
                    default:
                        AddOrderBy(m => m.Name);
                        break;
                }
            }
            else
                AddOrderBy(m => m.Name);
            #endregion

            ApplyPagination((productParams.PageIndex - 1) * productParams.PageSize, productParams.PageSize);
        }

        public ProductWithBrandAndCategorySpecs(int id) : base(m=>m.Id == id)
        {
            Includes.Add(m => m.Brand);
            Includes.Add(m => m.Category);
        }
    }
}
