using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Ministers_Diary.Models
{
    public class UserFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [Display(Name = "Full name")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Role is required.")]
        [Display(Name = "Role")]
        public string Role { get; set; } = "PA";

        [Display(Name = "Assigned Minister")]
        public string AssignedMinister { get; set; } = "Minister A";

        [Display(Name = "Status")]
        public bool IsActive { get; set; } = true;

        [Required(ErrorMessage = "Password is required.")]
        [Display(Name = "Password")]
        public string Password { get; set; } = "Gov@2026!Pa";

        public IEnumerable<SelectListItem> AvailableRoles { get; set; }
        public IEnumerable<SelectListItem> AvailableMinisters { get; set; }
    }
}

