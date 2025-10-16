using Kapsolah.Core.Model.Order_Aggregate;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Kapsolah.Api.Dtos
{
    public class OrderDto
    {
        [Required]
        public string BuyerEmail { get; set; }
        [Required]
        public string BasketId { get; set; }
        [Required]
        public int DeliveryMethod { get; set; }
        public AddressDto ShippingAddress { get; set; }
    }
}
