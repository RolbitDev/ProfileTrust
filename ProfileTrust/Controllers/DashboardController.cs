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
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }


        /// Displays the dashboard page with the current user's profile, studies, qualifications, work experiences, and reviews.

        public async Task<IActionResult> Index()
        {
            // Get the currently logged-in user
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction("Error", "Home");
            }

            // Retrieve the user's profile or create one if it doesn't exist
            var profile = await _context.Profiles.FirstOrDefaultAsync(p => p.UserId == user.Id);
            if (profile == null)
            {
                profile = new Profile
                {
                    UserId = user.Id,
                    FullName = user.FullName,
                    Country = string.Empty
                };
                _context.Profiles.Add(profile);
                await _context.SaveChangesAsync();
            }

            // Load all studies, qualifications, work experiences, and reviews related to the user
            var studies = await _context.Studies.Where(s => s.UserId == user.Id).ToListAsync();
            var qualifications = await _context.Qualifications.Where(q => q.UserId == user.Id).ToListAsync();
            var workExperiences = await _context.WorkExperiences.Where(w => w.UserId == user.Id).ToListAsync();
            var reviews = await _context.Reviews
                .Where(r => r.ProfileId == profile.Id)
                .Include(r => r.Reviewer)
                .OrderByDescending(r => r.DatePosted)
                .ToListAsync();

            // Prepare the view model with all loaded data
            var vm = new DashboardViewModel
            {
                User = user,
                Profile = profile,
                Studies = studies,
                Qualifications = qualifications,
                WorkExperiences = workExperiences,
                Reviews = reviews
            };

            return View(vm);
        }


        /// Shows the edit profile form pre-filled with the current user's and profile's data.

        public async Task<IActionResult> Edit()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction("Error", "Home");
            }

            var profile = await _context.Profiles.FirstOrDefaultAsync(p => p.UserId == user.Id);
            if (profile == null)
            {
                TempData["Error"] = "Profile not found.";
                return RedirectToAction("Error", "Home");
            }

            // Fill the view model with current profile and user data
            var vm = new EditProfileViewModel
            {
                FullName = profile.FullName ?? "",
                Email = user.Email,
                Country = profile.Country ?? "",
                Profession = profile.Profession,
                Location = profile.Location,
                Bio = profile.Bio,
                Visibility = profile.Visibility
            };

            return View(vm);
        }


        /// Handles the submission of the edit profile form and updates the user's profile and account information.

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditProfileViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction("Error", "Home");
            }

            var profile = await _context.Profiles.FirstOrDefaultAsync(p => p.UserId == user.Id);
            if (profile == null)
            {
                TempData["Error"] = "Profile not found.";
                return RedirectToAction("Error", "Home");
            }

            // Update profile fields
            profile.FullName = model.FullName;
            profile.Profession = model.Profession;
            profile.Location = model.Location;
            profile.Bio = model.Bio;
            profile.Country = model.Country;
            profile.Visibility = model.Visibility;

            // Update user fields
            user.FullName = model.FullName;
            user.Email = model.Email;

            _context.Update(profile);
            await _userManager.UpdateAsync(user);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Profile updated successfully.";
            return RedirectToAction("Index");
        }
    }
}
