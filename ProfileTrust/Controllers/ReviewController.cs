using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProfileTrust.Data;
using ProfileTrust.Models;
using ProfileTrust.Models.ViewModels;
using System.Security.Claims;

namespace ProfileTrust.Controllers
{
    public class ReviewController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ReviewController> _logger;

        public ReviewController(ApplicationDbContext context, ILogger<ReviewController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Display the review creation form for a specific profile
        [HttpGet]
        public async Task<IActionResult> Create(int profileId, string? returnUrl, string? query)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var profile = await _context.Profiles
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == profileId);

            if (profile == null)
            {
                TempData["Error"] = "Profile not found.";
                return RedirectToAction("Search", "Profile", new { query });
            }

            // Prevent users from reviewing their own profile
            if (currentUserId != null && profile.UserId == currentUserId)
            {
                TempData["Error"] = "You cannot review your own profile.";
                return RedirectToAction("Search", "Profile", new { query });
            }

            // Fetch public work experiences for the profile's user
            var workExperiences = await _context.WorkExperiences
                .Where(w => w.UserId == profile.UserId && w.Visibility == VisibilityStatus.Public)
                .ToListAsync();

            var vm = new CreateReviewViewModel
            {
                ProfileId = profileId,
                ProfileFullName = profile.FullName ?? "User",
                WorkExperienceSelectList = workExperiences
                    .Select(w => new SelectListItem($"{w.Company} - {w.Position} ({w.StartDate:yyyy-MM})", w.WorkExperienceId.ToString()))
                    .ToList()
            };

            // Add "Other" option for work experience
            vm.WorkExperienceSelectList.Add(new SelectListItem("Other", "-1"));

            ViewData["ReturnUrl"] = returnUrl ?? HttpContext.Request.Headers["Referer"].ToString();
            return View(vm);
        }

        // POST: Handle review creation form submission
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProfileId,Content,Rating,IsAnonymous,ReviewerName,WorkExperienceId,OtherWorkExperienceDescription")] CreateReviewViewModel model, string? returnUrl, string? query)
        {
            // Require reviewer name if not posting anonymously
            if (model.IsAnonymous != true && string.IsNullOrWhiteSpace(model.ReviewerName))
            {
                ModelState.AddModelError(nameof(model.ReviewerName), "Reviewer name is required if not anonymous.");
            }

            // Require description if "Other" work experience is selected
            if (model.WorkExperienceId == -1 && string.IsNullOrWhiteSpace(model.OtherWorkExperienceDescription))
            {
                ModelState.AddModelError(nameof(model.OtherWorkExperienceDescription), "Please specify other work experience description.");
            }

            if (!ModelState.IsValid)
            {
                // Re-populate select list and profile name for redisplay
                var profile = await _context.Profiles.FindAsync(model.ProfileId);
                if (profile != null)
                {
                    var workExperiences = await _context.WorkExperiences
                        .Where(w => w.UserId == profile.UserId && w.Visibility == VisibilityStatus.Public)
                        .ToListAsync();

                    model.WorkExperienceSelectList = workExperiences
                        .Select(w => new SelectListItem($"{w.Company} - {w.Position} ({w.StartDate:yyyy-MM})", w.WorkExperienceId.ToString()))
                        .ToList();

                    model.WorkExperienceSelectList.Add(new SelectListItem("Other", "-1"));
                    model.ProfileFullName = profile.FullName ?? "User";
                }
                ViewData["ReturnUrl"] = returnUrl;
                TempData["Error"] = "Please correct the validation errors.";
                return View(model);
            }

            try
            {
                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var profile = await _context.Profiles.FindAsync(model.ProfileId);

                if (profile == null)
                {
                    TempData["Error"] = "Profile not found.";
                    return RedirectToAction("Search", "Profile", new { query });
                }

                // Prevent self-reviewing
                if (currentUserId != null && profile.UserId == currentUserId)
                {
                    TempData["Error"] = "You cannot review your own profile.";
                    return RedirectToAction("Search", "Profile", new { query });
                }

                // Create new review entity
                var review = new Review
                {
                    ProfileId = model.ProfileId,
                    ReviewerId = model.IsAnonymous ? null : currentUserId,
                    ReviewerName = model.IsAnonymous ? null : model.ReviewerName?.Trim(),
                    Content = model.Content.Trim(),
                    Rating = model.Rating,
                    WorkExperienceId = model.WorkExperienceId == -1 ? null : model.WorkExperienceId,
                    OtherWorkExperienceDescription = model.WorkExperienceId == -1 ? model.OtherWorkExperienceDescription?.Trim() : null,
                    DatePosted = DateTime.UtcNow,
                    Visibility = VisibilityStatus.Private, // Set to private for moderation
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow
                };

                _context.Reviews.Add(review);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Thank you! Your review has been submitted and is awaiting moderation.";
                return RedirectToAction("Search", "Profile", new { query });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating review.");
                TempData["Error"] = "An error occurred while saving your review. Please try again.";
                return RedirectToAction("Search", "Profile", new { query });
            }
        }

        // POST: Delete a review by id
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, string? returnUrl)
        {
            try
            {
                var review = await _context.Reviews.FindAsync(id);
                if (review == null)
                {
                    TempData["Error"] = "Review not found.";
                    return Redirect(returnUrl ?? Url.Action("Index", "Dashboard"));
                }

                _context.Reviews.Remove(review);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Review deleted successfully.";
                return Redirect(returnUrl ?? Url.Action("Index", "Dashboard"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting review.");
                TempData["Error"] = "Failed to delete review. Please try again.";
                return Redirect(returnUrl ?? Url.Action("Index", "Dashboard"));
            }
        }

        // POST: Toggle the visibility (public/private) of a review
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleVisibility(int id, string? returnUrl)
        {
            try
            {
                var review = await _context.Reviews.FindAsync(id);
                if (review == null)
                {
                    TempData["Error"] = "Review not found.";
                    return Redirect(returnUrl ?? Url.Action("Index", "Dashboard"));
                }

                // Switch between public and private visibility
                review.Visibility = review.Visibility == VisibilityStatus.Public
                    ? VisibilityStatus.Private
                    : VisibilityStatus.Public;
                review.ModifiedDate = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                TempData["Success"] = review.Visibility == VisibilityStatus.Public
                    ? "Review approved and made public."
                    : "Review set to private and requires approval.";

                return Redirect(returnUrl ?? Url.Action("Index", "Dashboard"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling review visibility.");
                TempData["Error"] = "Failed to update review status. Please try again.";
                return Redirect(returnUrl ?? Url.Action("Index", "Dashboard"));
            }
        }
    }
}
