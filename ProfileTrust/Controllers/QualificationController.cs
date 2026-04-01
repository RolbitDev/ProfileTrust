using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProfileTrust.Data;
using ProfileTrust.Models;

namespace ProfileTrust.Controllers
{
    [Authorize]
    public class QualificationController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<QualificationController> _logger;

        public QualificationController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<QualificationController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // Displays the form for creating a new qualification
        public IActionResult Create(string? returnUrl)
        {
            // Set the return URL for redirection after creation
            ViewBag.ReturnUrl = returnUrl ?? Request.Headers["Referer"].ToString();
            return View(new Qualification());
        }

        // Handles the POST request to create a new qualification
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Qualification model, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                // Get the current user
                var user = await _userManager.GetUserAsync(User);
                // Set required fields
                model.UserId = user.Id;
                model.CreatedDate = DateTime.UtcNow;
                model.ModifiedDate = DateTime.UtcNow;

                // If IssuedDate was not provided, default it to ObtainedDate for consistency with the dashboard
                if (!model.IssuedDate.HasValue)
                    model.IssuedDate = model.ObtainedDate;

                // Add and save the new qualification
                _context.Qualifications.Add(model);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Qualification added successfully!";

                // Redirect to the return URL or dashboard
                if (!string.IsNullOrEmpty(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "Dashboard");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating qualification.");
                TempData["Error"] = "Failed to add qualification.";
                ModelState.AddModelError(string.Empty, "Failed to add qualification.");
                return View(model);
            }
        }

        // Displays the form for editing an existing qualification
        public async Task<IActionResult> Edit(int id, string? returnUrl)
        {
            var user = await _userManager.GetUserAsync(User);
            var qualification = await _context.Qualifications.FindAsync(id);

            // Ensure the qualification exists and belongs to the current user
            if (qualification == null || qualification.UserId != user.Id)
                return NotFound();

            ViewBag.ReturnUrl = returnUrl ?? Request.Headers["Referer"].ToString();
            return View(qualification);
        }

        // Handles the POST request to update an existing qualification
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Qualification model, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (id != model.QualificationId)
                return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var user = await _userManager.GetUserAsync(User);
                var qualification = await _context.Qualifications.FindAsync(id);

                // Ensure the qualification exists and belongs to the current user
                if (qualification == null || qualification.UserId != user.Id)
                    return NotFound();

                // Update fields
                qualification.Title = model.Title;
                qualification.Institution = model.Institution;
                qualification.ObtainedDate = model.ObtainedDate;
                qualification.IssuedDate = model.IssuedDate ?? model.ObtainedDate;
                qualification.Description = model.Description;
                qualification.Visibility = model.Visibility;
                qualification.ModifiedDate = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Qualification updated successfully!";

                if (!string.IsNullOrEmpty(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "Dashboard");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating qualification.");
                TempData["Error"] = "Failed to update qualification.";
                ModelState.AddModelError(string.Empty, "Failed to update qualification.");
                return View(model);
            }
        }

        // Handles the POST request to delete a qualification
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, string? returnUrl)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var qualification = await _context.Qualifications.FindAsync(id);

                // Ensure the qualification exists and belongs to the current user
                if (qualification == null || qualification.UserId != user.Id)
                    return NotFound();

                _context.Qualifications.Remove(qualification);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Qualification deleted successfully!";

                if (!string.IsNullOrEmpty(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "Dashboard");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting qualification.");
                TempData["Error"] = "Failed to delete qualification.";
                return RedirectToAction("Edit", new { id });
            }
        }

        // Handles AJAX POST request to toggle the visibility of a qualification
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleVisibility(int id)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var qualification = await _context.Qualifications
                    .FirstOrDefaultAsync(q => q.QualificationId == id && q.UserId == user.Id);

                if (qualification == null)
                    return Json(new { success = false, error = "Qualification not found or access denied." });

                // Toggle visibility status
                qualification.Visibility = qualification.Visibility == VisibilityStatus.Public
                    ? VisibilityStatus.Private
                    : VisibilityStatus.Public;
                qualification.ModifiedDate = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return Json(new
                {
                    success = true,
                    message = "Visibility updated successfully",
                    newStatus = qualification.Visibility.ToString()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling qualification visibility.");
                return Json(new { success = false, error = "An error occurred while updating visibility." });
            }
        }
    }
}
