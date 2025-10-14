using Kapsolah.Core.Model.Basket;
using System.ComponentModel.DataAnnotations;

namespace Kapsolah.Api.Dtos
{
    public class CustomerBasketDto
    {
        [Required]
        public string Id { get; set; }
        public List<BasketItem> BasketItems { get; set; }
    }
}
