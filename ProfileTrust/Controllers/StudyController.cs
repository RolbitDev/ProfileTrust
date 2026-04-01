using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProfileTrust.Data;
using ProfileTrust.Models;
using ProfileTrust.Models.ViewModels;

namespace ProfileTrust.Controllers
{
    [Authorize]
    public class StudyController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<StudyController> _logger;

        // Constructor: injects the database context, user manager, and logger
        public StudyController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, ILogger<StudyController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: Show the form to create a new study
        public IActionResult Create(string? returnUrl)
        {
            var model = new Study
            {
                StartDate = DateTime.Today,
                Visibility = VisibilityStatus.Public
            };
            ViewBag.ReturnUrl = returnUrl ?? Request.Headers["Referer"].ToString();
            return View(model);
        }

        // POST: Handle form submission for creating a new study
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Study model, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var user = await _userManager.GetUserAsync(User);
                model.UserId = user.Id;

                if (model.IsOngoing)
                    model.EndDate = null;

                model.CreatedDate = DateTime.UtcNow;
                model.ModifiedDate = DateTime.UtcNow;

                _context.Studies.Add(model);
                await _context.SaveChangesAsync();

                // If an expected qualification is provided, redirect to confirmation
                if (!string.IsNullOrEmpty(model.ExpectedQualification))
                    return RedirectToAction("ConfirmQualification", new { studyId = model.StudyId, returnUrl });

                TempData["Success"] = "Study added successfully!";

                if (!string.IsNullOrEmpty(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "Dashboard");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding study.");
                TempData["Error"] = "An error occurred while adding the study.";
                return View(model);
            }
        }

        // GET: Show the form to edit an existing study
        public async Task<IActionResult> Edit(int id, string? returnUrl)
        {
            try
            {
                var userId = _userManager.GetUserId(User);
                var study = await _context.Studies.FindAsync(id);
                if (study == null || study.UserId != userId)
                {
                    TempData["Error"] = "Study not found or access denied.";
                    return RedirectToAction("Index", "Dashboard");
                }

                ViewBag.ReturnUrl = returnUrl ?? Request.Headers["Referer"].ToString();
                return View(study);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading study for edit.");
                TempData["Error"] = "An error occurred while loading the study.";
                return RedirectToAction("Index", "Dashboard");
            }
        }

        // POST: Handle form submission for editing a study
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Study model, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (id != model.StudyId)
            {
                TempData["Error"] = "Invalid study ID.";
                return RedirectToAction("Index", "Dashboard");
            }

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var userId = _userManager.GetUserId(User);
                var study = await _context.Studies.FindAsync(id);
                if (study == null || study.UserId != userId)
                {
                    TempData["Error"] = "Study not found or access denied.";
                    return RedirectToAction("Index", "Dashboard");
                }

                // Update study properties
                study.Institution = model.Institution;
                study.CourseTitle = model.CourseTitle;
                study.StartDate = model.StartDate;
                study.EndDate = model.IsOngoing ? null : model.EndDate;
                study.IsOngoing = model.IsOngoing;
                study.ExpectedQualification = model.ExpectedQualification;
                study.Description = model.Description;
                study.Visibility = model.Visibility;
                study.ModifiedDate = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Study updated successfully!";

                if (!string.IsNullOrEmpty(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "Dashboard");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating study.");
                TempData["Error"] = "An error occurred while updating the study.";
                return View(model);
            }
        }

        // POST: Handle deletion of a study
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, string? returnUrl)
        {
            try
            {
                var userId = _userManager.GetUserId(User);
                var study = await _context.Studies.FindAsync(id);
                if (study == null || study.UserId != userId)
                {
                    TempData["Error"] = "Study not found or access denied.";
                    return RedirectToAction("Index", "Dashboard");
                }

                _context.Studies.Remove(study);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Study deleted successfully!";

                if (!string.IsNullOrEmpty(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "Dashboard");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting study.");
                TempData["Error"] = "An error occurred while deleting the study.";
                return RedirectToAction("Index", "Dashboard");
            }
        }

        // POST: Toggle the visibility of a study (AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleVisibility(int id)
        {
            try
            {
                var userId = _userManager.GetUserId(User);
                var study = await _context.Studies.FirstOrDefaultAsync(s => s.StudyId == id && s.UserId == userId);
                if (study == null)
                    return Json(new { success = false, error = "Study not found or access denied." });

                study.Visibility = study.Visibility == VisibilityStatus.Public ? VisibilityStatus.Private : VisibilityStatus.Public;
                study.ModifiedDate = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Visibility updated successfully.", newStatus = study.Visibility.ToString() });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling study visibility.");
                return Json(new { success = false, error = "An error occurred while updating visibility." });
            }
        }

        // GET: Show suggestion for qualification based on a study
        [HttpGet]
        public async Task<IActionResult> SuggestQualification(int studyId, string? returnUrl)
        {
            var userId = _userManager.GetUserId(User);
            var study = await _context.Studies.FirstOrDefaultAsync(s => s.StudyId == studyId && s.UserId == userId);

            if (study == null || string.IsNullOrWhiteSpace(study.ExpectedQualification))
            {
                TempData["Error"] = "Study not found or qualification suggestion unavailable.";
                return RedirectToAction("Index", "Dashboard");
            }

            ViewBag.ReturnUrl = returnUrl ?? Request.Headers["Referer"].ToString();
            return View(study);
        }

        // POST: Confirm and add suggested qualification (one-click path)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuggestQualificationConfirmed(int studyId, string? returnUrl)
        {
            var user = await _userManager.GetUserAsync(User);
            var study = await _context.Studies.FirstOrDefaultAsync(s => s.StudyId == studyId && s.UserId == user.Id);

            if (study == null || string.IsNullOrWhiteSpace(study.ExpectedQualification))
            {
                TempData["Error"] = "Study not found or qualification suggestion unavailable.";
                return RedirectToAction("Index", "Dashboard");
            }

            var qualification = new Qualification
            {
                UserId = user.Id,
                Title = study.ExpectedQualification,
                Institution = study.Institution,
                ObtainedDate = study.EndDate ?? DateTime.UtcNow,
                IssuedDate = study.EndDate,
                Description = study.Description,
                Visibility = study.Visibility,
                StudyId = study.StudyId,
                CreatedDate = DateTime.UtcNow,
                ModifiedDate = DateTime.UtcNow
            };

            _context.Qualifications.Add(qualification);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Qualification added based on your study!";

            if (!string.IsNullOrEmpty(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Dashboard");
        }

        // GET: Show confirmation form for qualification suggestion
        [HttpGet]
        public async Task<IActionResult> ConfirmQualification(int studyId, string? returnUrl)
        {
            var userId = _userManager.GetUserId(User);
            var study = await _context.Studies.FindAsync(studyId);
            if (study == null || study.UserId != userId)
            {
                TempData["Error"] = "Study not found or access denied.";
                return RedirectToAction("Index", "Dashboard");
            }

            var suggestion = new QualificationSuggestionViewModel
            {
                StudyId = study.StudyId,
                Title = study.ExpectedQualification ?? "",
                IssuedBy = study.Institution,
                IssueDate = study.EndDate ?? DateTime.UtcNow,
                Description = study.Description,
                Visibility = study.Visibility
            };
            ViewBag.ReturnUrl = returnUrl ?? Request.Headers["Referer"].ToString();
            return View(suggestion);
        }

        // POST: Handle confirmation of qualification suggestion
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmQualification(QualificationSuggestionViewModel model, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);

            var study = await _context.Studies
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StudyId == model.StudyId && s.UserId == user.Id);

            var obtained = study?.EndDate ?? model.IssueDate;

            var qualification = new Qualification
            {
                UserId = user.Id,
                Title = model.Title,
                Institution = model.IssuedBy,
                ObtainedDate = obtained,
                IssuedDate = model.IssueDate,
                Description = model.Description,
                Visibility = model.Visibility,
                StudyId = model.StudyId,
                CreatedDate = DateTime.UtcNow,
                ModifiedDate = DateTime.UtcNow
            };

            _context.Qualifications.Add(qualification);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Qualification confirmed and added!";

            if (!string.IsNullOrEmpty(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Dashboard");
        }
    }
}
