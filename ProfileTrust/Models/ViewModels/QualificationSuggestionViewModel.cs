using System.ComponentModel.DataAnnotations;

namespace ProfileTrust.Models.ViewModels
{

    /// ViewModel for suggesting a qualification based on a study entry.
    /// Used to transfer data between the UI and backend for qualification suggestions.

    public class QualificationSuggestionViewModel
    {
        // The ID of the related study entry. Required for linking the suggestion.
        [Required]
        public int StudyId { get; set; }

        // The title of the qualification being suggested.
        // Must be provided and cannot exceed 100 characters.
        [Required(ErrorMessage = "Qualification Title is required")]
        [StringLength(100, ErrorMessage = "Title cannot be longer than 100 characters.")]
        [Display(Name = "Qualification Title")]
        public string Title { get; set; } = string.Empty;

        // The name of the institution issuing the qualification.
        // Must be provided and cannot exceed 150 characters.
        [Required(ErrorMessage = "Institution is required")]
        [StringLength(150, ErrorMessage = "Institution cannot be longer than 150 characters.")]
        [Display(Name = "Issued By")]
        public string IssuedBy { get; set; } = string.Empty;

        // The date the qualification was issued.
        // Must be provided, must be a valid date, and cannot be in the future.
        [Required(ErrorMessage = "Issue Date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Issue Date")]
        [CustomValidation(typeof(QualificationSuggestionViewModel), nameof(ValidateIssueDate))]
        public DateTime IssueDate { get; set; }

        // Optional description/notes that will be saved on the qualification.
        [Display(Name = "Description / Notes")]
        [StringLength(1000)]
        public string? Description { get; set; }

        // The visibility status of the qualification suggestion (e.g., Public, Private, Custom).
        [Required]
        [Display(Name = "Visibility")]
        public VisibilityStatus Visibility { get; set; } = VisibilityStatus.Public;


        /// Validates that the IssueDate is not set in the future.

        /// <param name="date">The date to validate.</param>
        /// <param name="context">Validation context (not used).</param>
        /// <returns>ValidationResult indicating success or error message.</returns>
        public static ValidationResult? ValidateIssueDate(DateTime date, ValidationContext context)
        {
            if (date > DateTime.Today)
                return new ValidationResult("Issue Date cannot be in the future.");
            return ValidationResult.Success;
        }
    }
}
