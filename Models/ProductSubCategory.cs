using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employee_Management_System.Models
{
    public class ProductSubCategory
    {

        [Key]
        public int SubCategoryId { get; set; }
        [Required]
        public string SubCategoryName { get; set; } = "";

        [Required]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public ProductCategory? ProductCategory { get; set; } 
    }
}
