using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employee_Management_System.Models
{
    public class ProductType
    {
        [Key]
        public int TypeId { get; set; }
        [Required]
        public string TypeName { get; set; } = "";

        [Required]
        public int SubCategoryId { get; set; }

        [ForeignKey("SubCategoryId")]
        public ProductSubCategory? SubCategory { get; set; }
    }
}
