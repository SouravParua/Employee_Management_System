namespace Employee_Management_System.Models.ViewModel
{
    public class EditProfileByEmployeeViewModel
    {
        public required int EmployeeId {  get; set; }
        public required string FullName { get; set; }
        public required string PhoneNumber { get; set; }
        public required string ExistingImage { get; set; }
        public IFormFile? NewImage {  get; set; }
        public required string Email { get; set; }
        public int DesignationId { get; set; }

        // For displaying name
        public string? DesignationName { get; set; }
        public required decimal Salary { get; set; }

    }
}
