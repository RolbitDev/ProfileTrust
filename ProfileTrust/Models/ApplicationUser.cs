using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ProfileTrust.Models
{

    /// Extends the IdentityUser class to include additional profile details for a user.

    public class ApplicationUser : IdentityUser
    {
        // Backing field for FullName property, initialized to empty string
        private string _fullName = string.Empty;
        // Backing field for Profession property
        private string? _profession;
        // Backing field for Country property
        private string? _country;
        // Backing field for ProfileImageUrl property
        private string? _profileImageUrl;


        /// The user's full name. Required, max 100 characters, trims input.

        [Required(ErrorMessage = "Full name is required")]
        [MaxLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
        [Display(Name = "Full Name")]
        public string FullName
        {
            get => _fullName;
            set => _fullName = (value ?? string.Empty).Trim();
        }


        /// The user's profession. Optional, max 100 characters, trims input.

        [MaxLength(100, ErrorMessage = "Profession cannot exceed 100 characters.")]
        [Display(Name = "Profession")]
        public string? Profession
        {
            get => _profession;
            set => _profession = value?.Trim();
        }


        /// The user's country. Optional, max 100 characters, trims input.

        [MaxLength(100, ErrorMessage = "Country cannot exceed 100 characters.")]
        [Display(Name = "Country")]
        public string? Country
        {
            get => _country;
            set => _country = value?.Trim();
        }


        /// The user's profile image URL. Optional, must be a valid URL, trims input.

        [Url(ErrorMessage = "Please enter a valid URL.")]
        [Display(Name = "Profile Image URL")]
        public string? ProfileImageUrl
        {
            get => _profileImageUrl;
            set => _profileImageUrl = value?.Trim();
        }


        /// Returns the user's full name as the string representation.

        public override string ToString() => FullName;


        /// Determines if the user profile is complete (FullName and Email are not empty).

        public bool IsProfileComplete()
        {
            return !string.IsNullOrWhiteSpace(FullName)
                && !string.IsNullOrWhiteSpace(Email);
        }
    }
}
