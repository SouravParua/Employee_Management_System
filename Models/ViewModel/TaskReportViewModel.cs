namespace Employee_Management_System.Models.ViewModel
{
    public class TaskReportViewModel
    {
         public required int TaskId { get; set;}
        public required int EmployeeId { get; set;}
        public required string EmployeeName { get; set;}
        public required string EmployeeEmail { get; set;}
       
        public required string EmployeeImage { get; set;}
        public required string TaskAssignQuery { get; set;}
        public required DateTime TaskAssignDate { get; set;}
        public required DateTime TaskDueDate { get; set;}
        public required string TaskStatus { get; set;}
        public string? SubmissionNote { get; set; }
        public string? SubmissionFile { get; set; }
        public DateTime? SubmittedOn { get; set; }
    }
}
