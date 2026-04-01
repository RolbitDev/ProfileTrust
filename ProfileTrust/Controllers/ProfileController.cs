using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProfileTrust.Data;
using ProfileTrust.Models;
using ProfileTrust.Models.ViewModels;

namespace ProfileTrust.Controllers
{
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProfileController> _logger;

        public ProfileController(ApplicationDbContext context, ILogger<ProfileController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: /Profile/Search?query=someText
        // Searches for public profiles matching the query and returns a list of view models for display
        public async Task<IActionResult> Search(string query)
        {
            // Return empty results if the search query is empty or whitespace
            if (string.IsNullOrWhiteSpace(query))
                return View("SearchResults", new List<PublicProfileResultViewModel>());

            try
            {
                // Retrieve all public profiles with their associated user
                var profiles = await _context.Profiles
                    .Include(p => p.User)
                    .Where(p => p.Visibility == VisibilityStatus.Public)
                    .ToListAsync();

                // Filter profiles by query (case-insensitive) on name, profession, or location
                var filteredProfiles = profiles
                    .Where(p =>
                        (p.User?.FullName?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false) ||
                        (p.Profession?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false) ||
                        (p.Location?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false)
                    )
                    .ToList();

                var viewModels = new List<PublicProfileResultViewModel>();

                // For each matching profile, gather related public data and build the view model
                foreach (var profile in filteredProfiles)
                {
                    var userId = profile.UserId;

                    // Get public studies for the user
                    var studies = await _context.Studies
                        .Where(s => s.UserId == userId && s.Visibility == VisibilityStatus.Public)
                        .ToListAsync();

                    // Get public qualifications for the user
                    var qualifications = await _context.Qualifications
                        .Where(q => q.UserId == userId && q.Visibility == VisibilityStatus.Public)
                        .ToListAsync();

                    // Get public reviews for the profile, including reviewer info
                    var reviews = await _context.Reviews
                        .Where(r => r.ProfileId == profile.Id && r.Visibility == VisibilityStatus.Public)
                        .Include(r => r.Reviewer)
                        .ToListAsync();

                    // Get public work experiences for the user
                    var workExperiences = await _context.WorkExperiences
                        .Where(w => w.UserId == userId && w.Visibility == VisibilityStatus.Public)
                        .ToListAsync();

                    // Prepare dropdown items for review form (work experience selection)
                    var reviewDropdownItems = workExperiences
                        .Select(w => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(
                            $"{w.Company} - {w.Position} ({w.StartDate:yyyy-MM})",
                            w.WorkExperienceId.ToString()))
                        .ToList();

                    // Build the profile result view model
                    viewModels.Add(new PublicProfileResultViewModel
                    {
                        User = profile.User,
                        Profile = profile,
                        Visibility = profile.Visibility,
                        PublicStudies = studies,
                        PublicQualifications = qualifications,
                        PublicReviews = reviews,
                        PublicWorkExperiences = workExperiences,
                        NewReview = new CreateReviewViewModel
                        {
                            ProfileId = profile.Id,
                            ProfileFullName = profile.FullName ?? profile.User.FullName ?? "User",
                            WorkExperienceSelectList = reviewDropdownItems
                        }
                    });
                }

                // Return the search results view with the list of profile view models
                return View("SearchResults", viewModels);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during profile search.");
                TempData["Error"] = "An error occurred during profile search. Please try again later.";
                return View("SearchResults", new List<PublicProfileResultViewModel>());
            }
        }
    }
}
