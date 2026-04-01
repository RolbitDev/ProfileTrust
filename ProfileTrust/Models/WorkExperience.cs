using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProfileTrust.Models
{

    // Represents a user's work experience entry.

    public class WorkExperience
    {

        // Primary key for the WorkExperience entity.

        [Key]
        public int WorkExperienceId { get; set; }


        // Foreign key referencing the user who owns this work experience.

        public string UserId { get; set; } = string.Empty;


        // Navigation property to the associated ApplicationUser.

        [ForeignKey(nameof(UserId))]
        public ApplicationUser? User { get; set; }


        // Name of the company where the user worked.

        [Required(ErrorMessage = "Company name is required.")]
        [StringLength(200)]
        public string Company { get; set; } = string.Empty;


        // Position or job title held by the user.

        [Required(ErrorMessage = "Position is required.")]
        [StringLength(100)]
        public string Position { get; set; } = string.Empty;


        // Date when the user started this job.

        [Required(ErrorMessage = "Start date is required.")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }


        // Date when the user ended this job, if applicable.

        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }


        // Indicates if the job is ongoing (no end date).

        public bool IsOngoing { get; set; } = false;


        // Optional description of the work experience.

        [StringLength(1000)]
        public string? Description { get; set; }


        // Visibility status of this work experience entry.

        [Required]
        public VisibilityStatus Visibility { get; set; } = VisibilityStatus.Public;


        // Date and time when this entry was created (UTC).

        [DataType(DataType.DateTime)]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;


        // Date and time when this entry was last modified (UTC).

        [DataType(DataType.DateTime)]
        public DateTime ModifiedDate { get; set; } = DateTime.UtcNow;
    }
}
