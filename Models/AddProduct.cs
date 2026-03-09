using System.ComponentModel.DataAnnotations;

namespace Employee_Management_System.Models
{
    public class AddProduct
    {

        [Key]
        public int ProductId { get; set; }

        [Required]
        public required string ProductName { get; set; }

        [Required]
        public required string ProductDescription { get; set; }

        [Required]
        public required string ProductImage { get;set; }

        [Required]
        public required decimal ProductPrice { get;set; }
        [Required]
        public required decimal ProductQuantity { get;set; }
        [Required]
        public required string ProductMainCatagory { get; set; }
        [Required]
        public required string ProductSubCatagory { get; set; }
        [Required]
        public required string ProductType {  get; set; }
       
   


    }
}
