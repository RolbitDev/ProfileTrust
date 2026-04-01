using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProfileTrust.Models
{

    /// Represents a professional or academic qualification linked to a user (and optionally a study).

    public class Qualification
    {
        // Primary key for the Qualification entity
        [Key]
        public int QualificationId { get; set; }

        // The ID of the user who owns this qualification (required, never bound or validated by model binding)
        [BindNever, Required, ValidateNever]
        public string UserId { get; set; } = string.Empty;

        // Navigation property to the ApplicationUser entity (the user who owns this qualification)
        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }

        // The title or name of the qualification (required, max 200 characters)
        [Required, MaxLength(200)]
        [Display(Name = "Qualification Title")]
        public string Title { get; set; } = string.Empty;

        // The institution that issued the qualification (optional, max 200 characters)
        [MaxLength(200)]
        [Display(Name = "Institution")]
        public string? Institution { get; set; }

        // The date the qualification was obtained (required)
        [Display(Name = "Obtained Date")]
        [DataType(DataType.Date)]
        public DateTime ObtainedDate { get; set; }

        // The date the qualification was issued (optional)
        [Display(Name = "Issued Date")]
        [DataType(DataType.Date)]
        public DateTime? IssuedDate { get; set; }

        // Additional description or notes about the qualification (optional, max 1000 characters)
        [MaxLength(1000)]
        [Display(Name = "Description / Notes")]
        public string? Description { get; set; }

        // Visibility status of the qualification (required, defaults to Public)
        [Required]
        public VisibilityStatus Visibility { get; set; } = VisibilityStatus.Public;

        // Optional foreign key to a related Study entity
        public int? StudyId { get; set; }

        // Navigation property to the related Study entity
        [ForeignKey(nameof(StudyId))]
        public virtual Study? Study { get; set; }

        // The date and time when the qualification was created (set to UTC now by default)
        [DataType(DataType.DateTime)]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // The date and time when the qualification was last modified (set to UTC now by default)
        [DataType(DataType.DateTime)]
        public DateTime ModifiedDate { get; set; } = DateTime.UtcNow;
    }
}
