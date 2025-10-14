using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kapsolah.Core.Model.Basket
{
    public class BasketItem
    {
        public int Id { get; set; }
        public string MedicationName { get; set; }
        public string PictureUrl { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string Brand { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; }
    }
}
