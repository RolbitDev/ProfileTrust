using System.ComponentModel.DataAnnotations;

namespace ProfileTrust.Models.ViewModels
{

    /// ViewModel for editing a user's profile information in Razor Pages.
    /// Used to transfer validated user input between the UI and backend.

    public class EditProfileViewModel
    {

        /// The user's full name.
        /// Required. Maximum length: 100 characters.

        [Required(ErrorMessage = "Full name is required.")]
        [Display(Name = "Full Name")]
        [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
        public string FullName { get; set; } = string.Empty;


        /// The user's email address.
        /// Required. Must be a valid email format. Maximum length: 256 characters.

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        [Display(Name = "Email Address")]
        [StringLength(256, ErrorMessage = "Email cannot exceed 256 characters.")]
        public string Email { get; set; } = string.Empty;


        /// The user's country.
        /// Required. Maximum length: 100 characters.

        [Required(ErrorMessage = "Country is required.")]
        [Display(Name = "Country")]
        [StringLength(100, ErrorMessage = "Country cannot exceed 100 characters.")]
        public string Country { get; set; } = string.Empty;


        /// The user's profession.
        /// Optional. Maximum length: 100 characters.

        [MaxLength(100, ErrorMessage = "Profession cannot exceed 100 characters.")]
        [Display(Name = "Profession")]
        public string? Profession { get; set; }


        /// The user's location.
        /// Optional. Maximum length: 100 characters.

        [MaxLength(100, ErrorMessage = "Location cannot exceed 100 characters.")]
        [Display(Name = "Location")]
        public string? Location { get; set; }


        /// The user's biography or personal description.
        /// Optional. Maximum length: 1000 characters.

        [MaxLength(1000, ErrorMessage = "Bio cannot exceed 1000 characters.")]
        [Display(Name = "Bio")]
        public string? Bio { get; set; }


        /// The visibility setting for the user's profile.
        /// Uses the VisibilityStatus enum to determine who can view the profile.

        [Display(Name = "Profile Visibility")]
        public VisibilityStatus Visibility { get; set; }
    }
}
