#nullable enable

namespace ProfileTrust.Models.ViewModels
{

    /// ViewModel for displaying a public user profile, including user info, profile details,
    /// and collections of public studies, qualifications, reviews, and work experiences.

    public class PublicProfileResultViewModel
    {

        /// The user whose profile is being displayed.

        public ApplicationUser User { get; set; } = default!;


        /// The profile details associated with the user (may be null if not set).

        public Profile? Profile { get; set; }


        /// The visibility status of the profile (e.g., Public, Private).

        public VisibilityStatus Visibility { get; set; }


        /// List of studies that are publicly visible for this user.

        public IReadOnlyList<Study> PublicStudies { get; init; } = new List<Study>();


        /// List of qualifications that are publicly visible for this user.

        public IReadOnlyList<Qualification> PublicQualifications { get; init; } = new List<Qualification>();


        /// List of reviews that are publicly visible for this user.

        public IReadOnlyList<Review> PublicReviews { get; init; } = new List<Review>();


        /// List of work experiences that are publicly visible for this user.

        public IReadOnlyList<WorkExperience> PublicWorkExperiences { get; init; } = new List<WorkExperience>();


        /// Gets the full name to display, preferring the profile's full name, then the user's full name, then username.

        public string FullName => Profile?.FullName ?? User.FullName ?? User.UserName ?? "Unknown";


        /// Gets the profession to display, preferring the profile's profession, or a dash if not set.

        public string Profession => Profile?.Profession ?? "-";


        /// Gets the location to display, preferring the profile's location, or a dash if not set.

        public string Location => Profile?.Location ?? "-";


        /// Gets the bio to display, preferring the profile's bio, or a dash if not set.

        public string Bio => Profile?.Bio ?? "-";


        /// Used for displaying a blank or pre-filled review form on the profile page.

        public CreateReviewViewModel? NewReview { get; set; }
    }
}
