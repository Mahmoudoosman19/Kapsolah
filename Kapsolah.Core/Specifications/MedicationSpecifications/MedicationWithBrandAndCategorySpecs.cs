using Kapsolah.Core.Model.Medication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kapsolah.Core.Specifications.MedicationSpecifications
{
    public class MedicationWithBrandAndCategorySpecs : BaseSpecifications<Medication>
    {
        public MedicationWithBrandAndCategorySpecs(MedicationSpecificationsParams medParams) 
            : base(m=>
                (string.IsNullOrEmpty(medParams.Search) || m.Name.ToLower().Contains(medParams.Search)) &&
                (!medParams.BrandId.HasValue    || m.BrandId == medParams.BrandId) &&
                (!medParams.CategoryId.HasValue || m.CategoryId == medParams.CategoryId)
            )
        {
            Includes.Add(m => m.Brand);
            Includes.Add(m => m.Category);

            #region Sorting
            if (!string.IsNullOrEmpty(medParams.Sort))
            {
                switch (medParams.Sort)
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

            ApplyPagination((medParams.PageIndex - 1) * medParams.PageSize, medParams.PageSize);
        }

        public MedicationWithBrandAndCategorySpecs(int id) : base(m=>m.Id == id)
        {
            Includes.Add(m => m.Brand);
            Includes.Add(m => m.Category);
        }
    }
}
