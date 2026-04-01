using Microsoft.AspNetCore.Mvc;
using ProfileTrust.Models;
using System.Diagnostics;

namespace ProfileTrust.Controllers
{
    // Controller for handling home-related routes
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        // Constructor: injects a logger instance for this controller
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // Handles GET requests to the home page ("/")
        public IActionResult Index()
        {
            _logger.LogInformation("Accessed Home Index.");
            return View();
        }

        // Handles GET requests to the privacy policy page ("/Home/Privacy")
        public IActionResult Privacy()
        {
            _logger.LogInformation("Accessed Privacy Policy page.");
            return View();
        }

        // Handles GET requests to the about page ("/Home/About")
        public IActionResult About()
        {
            _logger.LogInformation("Accessed About page.");
            return View();
        }

        // Handles errors: logs the error and returns the error view with the request ID
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            _logger.LogError("An error occurred. Request ID: {RequestId}", requestId);
            return View(new ErrorViewModel { RequestId = requestId });
        }
    }
}
