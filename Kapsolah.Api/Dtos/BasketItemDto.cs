using System.ComponentModel.DataAnnotations;

namespace Kapsolah.Api.Dtos
{
    public class BasketItemDto
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public string MedicationName { get; set; }
        [Required]
        public string PictureUrl { get; set; }
        [Required]
        [Range(.1, double.MaxValue, ErrorMessage = "Price must be grater than zero")] 
        public decimal Price { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public string Brand { get; set; }
        [Required]
        public string Category { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "quantity must be grater than zero")] 
        public int Quantity { get; set; }
    }
}
