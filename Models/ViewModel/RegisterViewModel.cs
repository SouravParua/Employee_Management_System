using System.ComponentModel.DataAnnotations;

namespace Employee_Management_System.Models.ViewModel
{
    public class RegisterViewModel
    {
        [Key]
        public int UserId { get; set; }

        [Required] public string FullName { get; set; } = "";
        [Required, EmailAddress] public string Email { get; set; } = "";
        [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
        [Required, DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Password and Confirm Password must match")]
        public string ConformPassword { get; set; } = "";
        [Required, Phone] public string PhoneNumber { get; set; } = "";
        [Required] public string Role { get; set; } = "";

        [Required(ErrorMessage = "Select a department")]
        public int DepartmentId { get; set; }

        [Required(ErrorMessage = "Select a designation")]
        public int DesignationId { get; set; }

        public decimal? Salary { get; set; }

        [Required] public IFormFile? ImagePath { get; set; }
    }
}