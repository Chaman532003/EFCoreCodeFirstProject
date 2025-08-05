using System.ComponentModel.DataAnnotations;

namespace EFCoreCodeFirstProject.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        [Range(0.0, Double.MaxValue)]
        public decimal Price { get; set; }

        public string ImageUrl { get; set; }

        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        // Navigation
        public Category Category { get; set; }
    }
}
