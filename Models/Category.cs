using System.ComponentModel.DataAnnotations;

namespace API_CRAFTISTIC.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        public string Name { get; set; }

        // Add this for image storage
        public string ImagePath { get; set; }

        // Navigation property to Products
        public ICollection<Product> Products { get; set; }
    }

}
