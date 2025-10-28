using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Dashboard.Models;
using Dashboard.Services;

namespace Dashboard.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IPermissionService _permissionService;

        public HomeController(ILogger<HomeController> logger, IPermissionService permissionService)
        {
            _logger = logger;
            _permissionService = permissionService;
        }

        public async Task<IActionResult> Index()
        {
            // Check if user is logged in
            var userIdString = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdString))
            {
                return RedirectToAction("Login", "Auth");
            }

            // Get user information
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.UserEmail = HttpContext.Session.GetString("UserEmail");
            ViewBag.UserRoles = HttpContext.Session.GetString("UserRoles");

            // Get user permissions for dashboard
            if (int.TryParse(userIdString, out int userId))
            {
                var permissions = await _permissionService.GetUserPermissionsAsync(userId);
                ViewBag.UserPermissions = permissions;
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
