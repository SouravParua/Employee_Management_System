using Microsoft.AspNetCore.Mvc.Rendering;

namespace Employee_Management_System.Models.ViewModel
{
    public class EmployeeListViewModel
    {
        public int EmployeeId { get; set; }

        public string FullName { get; set; } = "";

        public string Email { get; set; } = "";

        public string PhoneNumber { get; set; } = "";

        public decimal Salary { get; set; }

        // This stores designation id (for dropdown / edit)
        public int DesignationId { get; set; }

        // This stores designation name (for display)
        public string Designation { get; set; } = "";

        public string ImagePath { get; set; } = "";

        // Dropdown list
        public List<SelectListItem>? DesignationList { get; set; }
    }
}