using AuthSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AuthSystem.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        // Smart redirect based on role
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var roles = await _userManager.GetRolesAsync(user);

            if (roles.Contains("Admin"))
                return RedirectToAction("AdminDashboard");
            if (roles.Contains("Manager"))
                return RedirectToAction("ManagerDashboard");

            return RedirectToAction("UserDashboard");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminDashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            ViewBag.UserName = user?.FullName ?? "Admin";
            ViewBag.Email = user?.Email;
            ViewBag.Department = user?.Department;
            ViewBag.CreatedAt = user?.CreatedAt;
            ViewBag.TotalUsers = _userManager.Users.Count();
            return View();
        }

        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> ManagerDashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            ViewBag.UserName = user?.FullName ?? "Manager";
            ViewBag.Email = user?.Email;
            ViewBag.Department = user?.Department;
            ViewBag.CreatedAt = user?.CreatedAt;
            return View();
        }

        [Authorize(Roles = "User")]
        public async Task<IActionResult> UserDashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            ViewBag.UserName = user?.FullName ?? "User";
            ViewBag.Email = user?.Email;
            ViewBag.Department = user?.Department;
            ViewBag.CreatedAt = user?.CreatedAt;
            return View();
        }
    }
}
