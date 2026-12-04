using System.ComponentModel.DataAnnotations;

namespace AgriSmartAI.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "RequiredField")]
        [StringLength(100, ErrorMessage = "InvalidLength")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "RequiredField")]
        [EmailAddress(ErrorMessage = "InvalidEmail")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "RequiredField")]
        [RegularExpression(@"^[6-9][0-9]{9}$",
            ErrorMessage = "InvalidMobile")]
        [Display(Name = "Mobile Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "RequiredField")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "PasswordLength")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "RequiredField")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare(nameof(Password),
            ErrorMessage = "PasswordMismatch")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "RequiredField")]
        [RegularExpression("^(Farmer|Buyer)$",
            ErrorMessage = "InvalidRole")]
        [Display(Name = "Register As")]
        public string Role { get; set; } = string.Empty;
    }
}