using System.ComponentModel.DataAnnotations;

namespace Ministers_Diary.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Official work email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid government email address.")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Display(Name = "Remember me")]
        public bool RememberMe { get; set; }

        public string ErrorMessage { get; set; }
    }
}

