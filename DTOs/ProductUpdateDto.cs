using System.ComponentModel.DataAnnotations;

namespace ASP_HW18.DTOs
{
    public class ProductUpdateDto
    {
        [Required, MinLength(3)]
        public string Name { get; set; } = string.Empty;

        [Required, MinLength(10)]
        public string Description { get; set; } = string.Empty;

        [Range(0.01, 100000)]
        public decimal Price { get; set; }

        [Range(0, 10000)]
        public int Quantity { get; set; }
    }
}
