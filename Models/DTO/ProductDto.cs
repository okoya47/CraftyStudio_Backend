using API_CRAFTISTIC.Models;

namespace API_CRAFTISTIC.Models.DTO
{
    public class ProductDto
    {
        public int ProductId { get; set; }
        public int CategoryId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; } // Add this for image upload
        public string ImagePath1 { get; set; }
        public string ImagePath2 { get; set; }
    }
}


