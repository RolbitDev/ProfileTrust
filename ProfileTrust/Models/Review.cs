using ProfileTrust.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


/// Represents a review left for a user profile, optionally linked to a work experience.

public class Review
{
    [Key]
    public int ReviewId { get; set; } // Primary key

    [Required]
    public int ProfileId { get; set; } // Foreign key to Profile

    [ForeignKey(nameof(ProfileId))]
    public Profile Profile { get; set; } = null!; // Navigation property to Profile

    public string? ReviewerId { get; set; } // Foreign key to ApplicationUser; nullable for anonymous reviewers

    [ForeignKey(nameof(ReviewerId))]
    public ApplicationUser? Reviewer { get; set; } // Navigation property to reviewer

    [StringLength(100)]
    public string? ReviewerName { get; set; } // Name for guest reviewers

    [Required]
    [StringLength(1000, ErrorMessage = "Review content cannot exceed 1000 characters.")]
    public string Content { get; set; } = string.Empty; // Review text

    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
    public int? Rating { get; set; } // Optional rating (1-5)

    [DataType(DataType.DateTime)]
    public DateTime DatePosted { get; set; } = DateTime.UtcNow; // When the review was posted

    [Required]
    public VisibilityStatus Visibility { get; set; } = VisibilityStatus.Private; // Visibility for moderation

    [DataType(DataType.DateTime)]
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow; // When the review was created

    [DataType(DataType.DateTime)]
    public DateTime ModifiedDate { get; set; } = DateTime.UtcNow; // When the review was last modified

    public int? WorkExperienceId { get; set; } // Optional link to a work experience

    [ForeignKey(nameof(WorkExperienceId))]
    public WorkExperience? WorkExperience { get; set; } // Navigation property to work experience

    [StringLength(200)]
    public string? OtherWorkExperienceDescription { get; set; } // Description if not linked to a WorkExperience
}
