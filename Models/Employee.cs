using System.ComponentModel.DataAnnotations;

namespace Employee_Management_System.Models
{
    public class Employee
    {
        [Key]
        public  int EmployeeId { get; set; }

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

        [Required]
        public int DepartmentId { get; set; }

        [Required]
        public int DesignationId { get; set; }

        public Department? Department { get; set; }

        public Designation? Designation { get; set; }

        [Required]
        public required decimal Salary { get; set; }

        [Required]
        public required string ImagePath { get; set; }
    }
}
