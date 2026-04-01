namespace ProfileTrust.Models.ViewModels
{

    /// ViewModel for displaying user dashboard data in Razor Pages.
    /// Aggregates all relevant user-related data for the dashboard view.

    public class DashboardViewModel
    {

        /// The currently logged-in user.

        public ApplicationUser User { get; set; }


        /// The user's profile details.

        public Profile Profile { get; set; }


        /// List of the user's studies (degrees, courses, etc.).

        public List<Study> Studies { get; set; } = new();


        /// List of the user's qualifications.

        public List<Qualification> Qualifications { get; set; } = new();


        /// List of the user's work experiences.

        public List<WorkExperience> WorkExperiences { get; set; } = new();


        /// List of reviews for the user's profile.

        public List<Review> Reviews { get; set; } = new();
    }
}
