using Kapsolah.Core.Model.Medication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kapsolah.Core.Specifications.MedicationSpecifications
{
    public class MedicationWithFiltersForCountSpecs : BaseSpecifications<Medication>
    {
        public MedicationWithFiltersForCountSpecs(MedicationSpecificationsParams medParams)
            : base(m =>
                (string.IsNullOrEmpty(medParams.Search) || m.Name.ToLower().Contains(medParams.Search)) &&
                (!medParams.BrandId.HasValue || m.BrandId == medParams.BrandId) &&
                (!medParams.CategoryId.HasValue || m.CategoryId == medParams.CategoryId)
            )
        { 

        }
    }
}
