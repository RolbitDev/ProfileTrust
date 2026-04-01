using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProfileTrust.Data;
using ProfileTrust.Models;
using System.Security.Claims;

namespace ProfileTrust.Controllers
{
    // Controller for handling user account actions: registration, login, and logout
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;     // Manages user-related operations
        private readonly SignInManager<ApplicationUser> _signInManager; // Handles sign-in and sign-out
        private readonly ILogger<AccountController> _logger;            // Logs errors and information
        private readonly ApplicationDbContext _db;                      //  Core context

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ILogger<AccountController> logger,
            ApplicationDbContext db)                                    //  inject context
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _db = db;
        }

        // GET: Shows the registration form to the user
        [HttpGet]
        public IActionResult Register() => View();

        // POST: Handles registration form submission
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Create a new ApplicationUser instance with data from the registration form
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = $"{model.FirstName} {model.LastName}",
                Country = model.Country,
                Profession = model.Profession,
                ProfileImageUrl = null
            };

            try
            {
                // Attempt to create the user in the database
                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    // Create the Profile row so Dashboard has data to display
                    var profile = new Profile
                    {
                        UserId = user.Id,

                        Profession = (model.Profession ?? string.Empty).Trim(),
                        Country = (model.Country ?? string.Empty).Trim()

                    };

                    _db.Profiles.Add(profile);
                    await _db.SaveChangesAsync();

                    // Add a claim for the user's full name
                    await _userManager.AddClaimAsync(user, new Claim("FullName", user.FullName));

                    // Automatically sign in the user after successful registration
                    await _signInManager.SignInAsync(user, isPersistent: false);

                    // Go to Dashboard so the user immediately sees their data
                    return RedirectToAction("Index", "Dashboard");
                }

                // Add any errors from the user creation process to the ModelState
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user registration.");
                ModelState.AddModelError(string.Empty, "Unexpected error occurred. Please try again.");
            }

            return View(model);
        }

        // GET: Shows the login form to the user
        [HttpGet]
        public IActionResult Login() => View();

        // POST: Handles login form submission
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                // Attempt to sign in the user with the provided credentials
                var result = await _signInManager.PasswordSignInAsync(
                    model.Email,
                    model.Password,
                    false,
                    lockoutOnFailure: false);

                if (result.Succeeded)
                    return RedirectToAction("Index", "Dashboard");

                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login.");
                ModelState.AddModelError(string.Empty, "Unexpected error occurred. Please try again.");
            }

            return View(model);
        }

        // POST: Logs out the currently signed-in user
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
