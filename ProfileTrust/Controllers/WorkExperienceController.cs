using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProfileTrust.Data;
using ProfileTrust.Models;

namespace ProfileTrust.Controllers
{
    [Authorize]
    public class WorkExperienceController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<WorkExperienceController> _logger;

        public WorkExperienceController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, ILogger<WorkExperienceController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // Redirects to the Dashboard index page
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Dashboard");
        }

        // GET: Shows the form to create a new work experience
        public IActionResult Create(string? returnUrl)
        {
            var model = new WorkExperience
            {
                StartDate = DateTime.Today
            };
            // Set the return URL for navigation after form submission
            ViewBag.ReturnUrl = returnUrl ?? Request.Headers["Referer"].ToString();
            return View(model);
        }

        // POST: Handles creation of a new work experience
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WorkExperience model, string? returnUrl)
        {
            var user = await _userManager.GetUserAsync(User);
            model.UserId = user.Id;

            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid WorkExperience model: {@Errors}", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                TempData["Error"] = "Please correct the validation errors.";
                return View(model);
            }

            try
            {
                model.CreatedDate = DateTime.UtcNow;
                model.ModifiedDate = DateTime.UtcNow;

                _context.WorkExperiences.Add(model);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Work experience added successfully!";

                if (!string.IsNullOrEmpty(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "Dashboard");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating work experience.");
                TempData["Error"] = "Failed to add work experience. Please try again.";
                ModelState.AddModelError(string.Empty, "Failed to add work experience.");
                return View(model);
            }
        }

        // GET: Shows the form to edit an existing work experience
        public async Task<IActionResult> Edit(int id, string? returnUrl)
        {
            var user = await _userManager.GetUserAsync(User);
            var experience = await _context.WorkExperiences.FindAsync(id);

            // Only allow editing if the experience belongs to the current user
            if (experience == null || experience.UserId != user.Id)
                return NotFound();

            ViewBag.ReturnUrl = returnUrl ?? Request.Headers["Referer"].ToString();
            return View(experience);
        }

        // POST: Handles updating an existing work experience
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, WorkExperience model, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (id != model.WorkExperienceId)
            {
                TempData["Error"] = "Invalid work experience ID.";
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please correct the validation errors.";
                return View(model);
            }

            try
            {
                var user = await _userManager.GetUserAsync(User);
                var experience = await _context.WorkExperiences.FindAsync(id);

                // Only allow updating if the experience belongs to the current user
                if (experience == null || experience.UserId != user.Id)
                {
                    TempData["Error"] = "Work experience not found or access denied.";
                    return NotFound();
                }

                // Update fields
                experience.Company = model.Company;
                experience.Position = model.Position;
                experience.StartDate = model.StartDate;
                experience.EndDate = model.EndDate;
                experience.IsOngoing = model.IsOngoing;
                experience.Description = model.Description;
                experience.Visibility = model.Visibility;
                experience.ModifiedDate = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Work experience updated successfully!";

                if (!string.IsNullOrEmpty(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "Dashboard");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating work experience.");
                TempData["Error"] = "Failed to update work experience. Please try again.";
                ModelState.AddModelError(string.Empty, "Failed to update work experience.");
                return View(model);
            }
        }

        // POST: Handles deletion of a work experience
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, string? returnUrl)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var experience = await _context.WorkExperiences.FindAsync(id);

                // Only allow deletion if the experience belongs to the current user
                if (experience == null || experience.UserId != user.Id)
                {
                    TempData["Error"] = "Work experience not found or access denied.";
                    return NotFound();
                }

                _context.WorkExperiences.Remove(experience);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Work experience deleted successfully!";

                if (!string.IsNullOrEmpty(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "Dashboard");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting work experience.");
                TempData["Error"] = "Failed to delete work experience. Please try again.";
                return RedirectToAction("Edit", new { id });
            }
        }

        // POST: Toggles the visibility status of a work experience (AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleVisibility(int id)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var experience = await _context.WorkExperiences.FirstOrDefaultAsync(w => w.WorkExperienceId == id && w.UserId == user.Id);

                if (experience == null)
                    return Json(new { success = false, error = "Work experience not found or access denied." });

                // Toggle between Public and Private
                experience.Visibility = experience.Visibility == VisibilityStatus.Public
                    ? VisibilityStatus.Private
                    : VisibilityStatus.Public;
                experience.ModifiedDate = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return Json(new
                {
                    success = true,
                    message = "Visibility updated successfully",
                    newStatus = experience.Visibility.ToString()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling work experience visibility.");
                return Json(new { success = false, error = "An error occurred while updating visibility." });
            }
        }
    }
}