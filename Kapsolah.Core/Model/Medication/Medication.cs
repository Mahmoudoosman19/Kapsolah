using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kapsolah.Core.Model.Medication
{
    public class Medication : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string PictureUrl { get; set; }
        public decimal Price { get; set; }

        public int BrandId { get; set; }
        public MedicationBrand Brand { get; set; }

        public int CategoryId { get; set; }
        public MedicationCategory Category { get; set; }
    }
}
