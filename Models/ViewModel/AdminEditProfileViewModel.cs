using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Employee_Management_System.Models.ViewModel
{
    public class AdminEditProfileViewModel
    {
        public int AdminId { get; set; }

        [Required]
        public string FullName { get; set; } = "";

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required, Phone]
        public string PhoneNumber { get; set; } = "";

        [Required]
        public int DesignationId { get; set; }  // store the selected ID

        public string? DesignationName { get; set; }  // optional, for display

        public List<SelectListItem> DesignationList { get; set; } = new List<SelectListItem>();  // dropdown items

        public string? ExistingImage { get; set; }
        public IFormFile? NewImage { get; set; }
    }
}