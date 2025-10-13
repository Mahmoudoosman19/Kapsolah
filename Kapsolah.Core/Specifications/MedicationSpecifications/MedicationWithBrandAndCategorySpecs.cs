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
        public MedicationWithBrandAndCategorySpecs() : base()
        {
            Includes.Add(m => m.Brand);
            Includes.Add(m => m.Category);
        }

        public MedicationWithBrandAndCategorySpecs(int id) : base(m=>m.Id == id)
        {
            Includes.Add(m => m.Brand);
            Includes.Add(m => m.Category);
        }
    }
}
