using System.ComponentModel.DataAnnotations;

namespace Employee_Management_System.Models.ViewModel
{
    public class AddProductViewModel
    {
        [Required]
        public string ProductName { get; set; } = "";

        [Required]
        public string ProductDescription { get; set; } = "";

        [Required]
        public decimal ProductPrice { get; set; }

        [Required]
        public decimal ProductQuantity { get; set; }

        [Required]
        public int ProductMainCategoryId { get; set; }

        [Required]
        public int ProductSubCategoryId { get; set; }

        [Required]
        public int ProductTypeId { get; set; }

        [Required]
        public IFormFile? ProductImage { get; set; }

        // For dropdowns
        public IEnumerable<ProductCategory>? Categories { get; set; }
        public IEnumerable<ProductSubCategory>? SubCategories { get; set; }
        public IEnumerable<ProductType>? ProductTypes { get; set; }
    }
}
