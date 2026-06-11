using System.ComponentModel.DataAnnotations;

namespace Dark_Souls_1_Wiki.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        [StringLength(25, MinimumLength = 3, ErrorMessage = "The display name must be between 3 and 25 characters.")]
        [Display(Name = "Display Name (Username)")]
        public string UserName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
    }
}
