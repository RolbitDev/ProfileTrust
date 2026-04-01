using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace ProfileTrust.Models.ViewModels
{

    /// ViewModel for creating a review for a profile.

    public class CreateReviewViewModel
    {

        /// The ID of the profile being reviewed.

        public int ProfileId { get; set; }


        /// The user ID of the profile owner (used to prevent self-reviews).

        public string ProfileUserId { get; set; } = string.Empty;


        /// The full name of the profile being reviewed (for display).

        [Display(Name = "Profile")]
        public string ProfileFullName { get; set; } = string.Empty;


        /// The content of the review.

        [Required(ErrorMessage = "Review content is required")]
        [StringLength(1000, ErrorMessage = "Review cannot exceed 1000 characters")]
        [Display(Name = "Review Content")]
        public string Content { get; set; } = string.Empty;


        /// The rating given in the review (1-5).

        [Required(ErrorMessage = "Please select a rating")]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        [Display(Name = "Rating")]
        public int? Rating { get; set; }


        /// Indicates if the review is posted anonymously.

        [Display(Name = "Post Anonymously")]
        public bool IsAnonymous { get; set; } = false;


        /// The name of the reviewer (required if not anonymous).

        [RequiredIfNotAnonymous(nameof(IsAnonymous), ErrorMessage = "Reviewer name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        [Display(Name = "Your Name")]
        public string? ReviewerName { get; set; }


        /// The ID of the related work experience (optional).

        [Display(Name = "Related Work Experience")]
        public int? WorkExperienceId { get; set; }


        /// Description for "Other" work experience (required if WorkExperienceId == -1).

        [RequiredIfOtherWorkExperience(nameof(WorkExperienceId), ErrorMessage = "Please describe your work experience")]
        [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters")]
        [Display(Name = "Other Experience Description")]
        public string? OtherWorkExperienceDescription { get; set; }


        /// List of work experience options for selection in the UI.

        [Display(Name = "Work Experience")]
        public List<SelectListItem> WorkExperienceSelectList { get; set; } = new List<SelectListItem>();
    }


    /// Validation attribute: Requires ReviewerName if IsAnonymous is false.

    public class RequiredIfNotAnonymousAttribute : ValidationAttribute
    {
        private readonly string _propertyName;

        public RequiredIfNotAnonymousAttribute(string propertyName)
        {
            _propertyName = propertyName;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var property = validationContext.ObjectType.GetProperty(_propertyName);
            if (property == null)
                return new ValidationResult($"Unknown property: {_propertyName}");

            var isAnonymous = (bool)property.GetValue(validationContext.ObjectInstance);

            if (!isAnonymous && string.IsNullOrWhiteSpace(value?.ToString()))
            {
                return new ValidationResult(ErrorMessage);
            }

            return ValidationResult.Success;
        }
    }


    /// Validation attribute: Requires OtherWorkExperienceDescription if WorkExperienceId == -1.

    public class RequiredIfOtherWorkExperienceAttribute : ValidationAttribute
    {
        private readonly string _propertyName;

        public RequiredIfOtherWorkExperienceAttribute(string propertyName)
        {
            _propertyName = propertyName;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var property = validationContext.ObjectType.GetProperty(_propertyName);
            if (property == null)
                return new ValidationResult($"Unknown property: {_propertyName}");

            var workExperienceId = (int?)property.GetValue(validationContext.ObjectInstance);

            if (workExperienceId == -1 && string.IsNullOrWhiteSpace(value?.ToString()))
            {
                return new ValidationResult(ErrorMessage);
            }

            return ValidationResult.Success;
        }
    }
}