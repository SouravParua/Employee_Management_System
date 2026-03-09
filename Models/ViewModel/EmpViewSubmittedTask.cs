namespace Employee_Management_System.Models.ViewModel
{
    public class EmpViewSubmittedTask
    {
        public required int TaskId { get; set; }

        public required string AdminName { get; set; }
        public required string AdminEmail { get; set; }

       
        public required string TaskQuery { get; set; }
        public required DateTime TaskAssignDate { get; set; }
        public required DateTime TaskDueDate { get; set; }
        public required string TaskStatus { get; set; }

      
        public  string? SubmissionNote { get; set; }
        public  string? SubmissionFile { get; set; }
        public required DateTime SubmittedOn { get; set; }
    }
}
