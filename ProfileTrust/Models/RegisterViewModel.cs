using System.ComponentModel.DataAnnotations;

namespace ProfileTrust.Models
{

    /// Represents the data required for user registration.

    public class RegisterViewModel
    {
        // User's first name (required, max 50 characters)
        [Required(ErrorMessage = "First name is required")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        // User's last name (required, max 50 characters)
        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        // User's email address (required, must be a valid email format)
        [Required(ErrorMessage = "Email address is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        // User's country (required, max 100 characters)
        [Required(ErrorMessage = "Country is required")]
        [StringLength(100, ErrorMessage = "Country name cannot exceed 100 characters")]
        [Display(Name = "Country")]
        public string Country { get; set; } = string.Empty;

        // User's profession (required, max 100 characters)
        [Required(ErrorMessage = "Profession is required")]
        [StringLength(100, ErrorMessage = "Profession cannot exceed 100 characters")]
        [Display(Name = "Profession")]
        public string Profession { get; set; } = string.Empty;

        // User's password (required, min 6 and max 100 characters, input masked)
        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long")]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;

        // Confirmation of the user's password (required, must match Password, input masked)
        [Required(ErrorMessage = "Confirm password is required")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
