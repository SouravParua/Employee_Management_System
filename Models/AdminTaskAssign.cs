using System.ComponentModel.DataAnnotations;

namespace Employee_Management_System.Models
{
    public class AdminTaskAssign
    {
        [Key]
        public  int TaskId { get; set; }
        [Required]
        public required int AdminId { get; set; }
        [Required]
        public required int EmployeeId { get; set; }

        [Required]
        public required string EmployeeName { get; set; }

        [Required]
        public required string EmployeeEmail { get; set; }
        [Required]
        public required string TaskQuery { get; set; }
        [Required]
        public required DateTime TaskAssignDateTime { get; set; }
        [Required]
        public required DateTime TaskDueDateTime { get; set; }

        [Required]
        public required string EmployeeImage { get; set; }
        [Required]
        public required string TaskStatus { get; set; } = "Pending";

        [Required]
        public required ICollection<SubmitTask> SubmitTasks { get; set; }

        public required Admin Admin { get; set; }

        public required Employee Employee { get; set; }
    }
}
