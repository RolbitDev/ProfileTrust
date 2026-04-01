using System.ComponentModel.DataAnnotations;

namespace ProfileTrust.Models
{

    /// Represents the data required for the user login form.

    public class LoginViewModel
    {
        // The user's email address.
        // Required and must be in a valid email format.
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        // The user's password.
        // Required and input is treated as a password field.
        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;
    }
}
