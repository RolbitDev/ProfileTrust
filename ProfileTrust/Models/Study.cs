using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProfileTrust.Models
{

    // Represents a formal study (degree, course, etc.) linked to a user.

    public class Study
    {
        // Primary key for the Study entity
        [Key]
        public int StudyId { get; set; }

        // The ID of the user who owns this study record (not settable via model binding)
        [BindNever]
        public string UserId { get; set; } = string.Empty;

        // Navigation property to the ApplicationUser entity
        [ForeignKey(nameof(UserId))]
        public ApplicationUser? User { get; set; }

        // Name of the institution where the study was undertaken (required, max 200 chars)
        [Required]
        [StringLength(200, ErrorMessage = "Institution name cannot exceed 200 characters.")]
        [Display(Name = "Institution Name")]
        public string Institution { get; set; } = string.Empty;

        // Title of the degree or course (required, max 200 chars)
        [Required]
        [StringLength(200, ErrorMessage = "Course title cannot exceed 200 characters.")]
        [Display(Name = "Degree/Course Title")]
        public string CourseTitle { get; set; } = string.Empty;

        // Date when the study started (required)
        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        // Date when the study ended (optional)
        [DataType(DataType.Date)]
        [Display(Name = "End Date")]
        public DateTime? EndDate { get; set; }

        // Indicates if the study is still ongoing
        [Display(Name = "Still Studying")]
        public bool IsOngoing { get; set; } = false;

        // Expected qualification upon completion (optional, max 200 chars)
        [StringLength(200, ErrorMessage = "Expected qualification cannot exceed 200 characters.")]
        [Display(Name = "Expected Qualification")]
        public string? ExpectedQualification { get; set; }

        // Additional description or notes about the study (optional, max 1000 chars)
        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        [Display(Name = "Description / Notes")]
        public string? Description { get; set; }

        // Visibility status of the study record (required)
        [Required]
        public VisibilityStatus Visibility { get; set; } = VisibilityStatus.Public;

        // Date and time when the study record was created
        [DataType(DataType.DateTime)]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Date and time when the study record was last modified
        [DataType(DataType.DateTime)]
        public DateTime ModifiedDate { get; set; } = DateTime.UtcNow;
    }
}
