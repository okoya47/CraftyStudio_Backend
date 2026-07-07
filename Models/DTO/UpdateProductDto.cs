namespace API_CRAFTISTIC.Models.DTO
{
    public class UpdateProductDto
    {
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public string Description { get; set; }
        public IFormFile ImageFile { get; set; } // Add this for image upload
        public IFormFile ImageFile1 { get; set; }
        public IFormFile ImageFile2 { get; set; }


    }
}
