using System.ComponentModel.DataAnnotations;

namespace Employee_Management_System.Models
{
    public class Department
    {
        [Required]
        public int DepartmentId { get; set; }
        [Required]
        public required string DepartmentName { get; set; }
        [Required]
        public required string Role { get; set; }
    }
}
