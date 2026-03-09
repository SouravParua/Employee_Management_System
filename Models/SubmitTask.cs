using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employee_Management_System.Models
{
    public class SubmitTask
    {
        
        [Key]
          public  int SubmitTaskId { get; set;}
        [Required]
        public required int TaskId {  get; set;}

        [ForeignKey("TaskId")]
        public  AdminTaskAssign? AdminTaskAssign { get; set;}

        [Required]
        public required int EmployeeId{  get; set;}
        [Required]
        public required string SubmissionStatus {  get; set;}

      
        public string? SubmissionNote {  get; set;}

    
        public  string? TaskFile {  get; set;}

        [Required]
        public required DateTime SubmittedOn {  get; set;}
        
    }
}
