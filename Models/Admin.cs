using System.ComponentModel.DataAnnotations;

namespace Employee_Management_System.Models
{
    public class Admin
    {
        [Key]
        public int AdminId { get; set; }

        [Required]
        public required string FullName { get; set; }

        [Required]
        public required string Email { get; set; }

        [Required]
        public required string Password { get; set; }

        [Required]
        public required string ConformPassword { get; set; }

        [Required]
        public required string PhoneNumber { get; set; }

        // Foreign Keys
        [Required]
        public int DepartmentId { get; set; }

        [Required]
        public int DesignationId { get; set; }

        // Navigation Properties
        public Department? Department { get; set; }
        public Designation? Designation { get; set; }

        [Required]
        public required string ImagePath { get; set; }
    }
}