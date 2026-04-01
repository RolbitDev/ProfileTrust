using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProfileTrust.Models
{

    /// Represents a user profile associated one-to-one with an ApplicationUser.

    public class Profile
    {
        // Primary key for the Profile entity
        [Key]
        public int Id { get; set; }

        // Foreign key referencing the associated ApplicationUser
        [Required]
        [ForeignKey(nameof(User))]
        public string UserId { get; set; } = string.Empty;

        // The full name of the user (optional, max 100 characters)
        [MaxLength(100)]
        public string? FullName { get; set; }

        // The profession of the user (optional, max 100 characters)
        [MaxLength(100)]
        public string? Profession { get; set; }

        // The location of the user (optional, max 100 characters)
        [MaxLength(100)]
        public string? Location { get; set; }

        // A short biography of the user (optional, max 1000 characters)
        [MaxLength(1000)]
        public string? Bio { get; set; }

        // The country of the user (required, max 100 characters)
        [MaxLength(100)]
        public string Country { get; set; } = string.Empty;

        // The visibility status of the profile (default is Private)
        public VisibilityStatus Visibility { get; set; } = VisibilityStatus.Private;

        // Navigation property to the associated ApplicationUser
        public virtual ApplicationUser? User { get; set; }
    }
}
