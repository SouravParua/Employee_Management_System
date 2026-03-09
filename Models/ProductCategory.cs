using System.ComponentModel.DataAnnotations;

namespace Employee_Management_System.Models
{
    public class ProductCategory
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        public string CategoryName { get; set; } = "";
    }
}
