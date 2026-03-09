namespace Employee_Management_System.Models.ViewModel
{
    public class AdminTaskAssignViewModel
    {
        
            public required int AdminId { get; set; }

            public required int EmployeeId { get; set; }

            public required string EmployeeName { get; set; }
            public required string EmployeeEmail { get; set; }

            public required string EmployeeImage { get; set; }

            public  string? TaskDescription { get; set; }

            public required DateTime AssignDateTime { get; set; }
            public  DateTime DueDateTime { get; set; }
         public required string TaskStatus { get; set; } = "Pending";

       
    }


    }

