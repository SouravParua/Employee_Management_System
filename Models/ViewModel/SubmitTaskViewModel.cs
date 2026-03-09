namespace Employee_Management_System.Models.ViewModel
{
    public class SubmitTaskViewModel
    {
        public required int TaskId {  get; set; }
        
        public required int EmployeeId {  get; set; }

        public required string EmployeeName {  get; set; }

        public required string AdminEmail { get; set; }

        public required string AdminPhoneNumber { get; set; }

        public required string SubmissionStatus {  get; set; }

        public required string TaskQuery { get; set; }

        public required DateTime TaskAssignDateTime { get; set; }

        public required DateTime TaskDueDateTime { get; set; }

        public string? SubmissionNote {  get; set; }
        public IFormFile? TaskFile { get; set; }

       
    }
}
