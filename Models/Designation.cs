using System.ComponentModel.DataAnnotations;

namespace Employee_Management_System.Models
{
    public class Designation
    {
        [Required]
        public int DesignationId { get; set; }
        [Required]
        public required string DesignationName { get; set; }
        [Required]
        public required int DepartmentId { get; set; }
     
        public  Department? Department { get; set; }
    }
}
