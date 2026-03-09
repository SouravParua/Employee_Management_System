using System.ComponentModel.DataAnnotations;

namespace Employee_Management_System.Models.ViewModel
{
    public class SubmitTaskPostViewModel
    {
        [Required]
        public int TaskId { get; set; }

        [Required]
        public required string SubmissionStatus { get; set; }

        public string? SubmissionNote { get; set; }

        public IFormFile? TaskFile { get; set; }
    }
}
