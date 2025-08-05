using System.ComponentModel.DataAnnotations;

namespace EFCoreCodeFirstProject.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required]
        public string Name { get; set; }

        // Navigation
        public ICollection<Product> Products { get; set; }
    }
}
