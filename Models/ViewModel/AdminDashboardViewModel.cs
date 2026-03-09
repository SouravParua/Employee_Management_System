namespace Employee_Management_System.Models.ViewModel
{
    public class AdminDashboardViewModel
    {
        public int AdminId { get; set; }

        public required string FullName { get; set; }

        public required string Email { get; set; }

        public required string PhoneNumber { get; set; }

        // Foreign Key
        public int DesignationId { get; set; }

        // For displaying name
        public string? DesignationName { get; set; }

        public string? ImagePath { get; set; }
    }
}