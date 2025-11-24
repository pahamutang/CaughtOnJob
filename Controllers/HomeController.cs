using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using CaughtOnJob.Data;
using CaughtOnJob.Models;

namespace CaughtOnJob.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            // Redirect authenticated users to their dashboard
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    if (await _userManager.IsInRoleAsync(user, "JobSeeker"))
                    {
                        return RedirectToAction("JobSeekerDashboard", "Dashboard");
                    }
                    if (await _userManager.IsInRoleAsync(user, "Company"))
                    {
                        return RedirectToAction("CompanyDashboard", "Dashboard");
                    }
                    if (await _userManager.IsInRoleAsync(user, "Admin"))
                    {
                        return RedirectToAction("AdminDashboard", "Dashboard");
                    }
                }
            }

            var recentJobs = await _context.Jobs
                .Where(j => j.Status == "Active")
                .OrderByDescending(j => j.PostedDate)
                .Take(6)
                .ToListAsync();

            ViewBag.RecentJobs = recentJobs;
            return View();
        }

        // Simple Authenticated action to mirror previous redirects from AccountController
        public IActionResult Authenticated()
        {
            // If a specific view exists under Views/Home/Authenticated.cshtml it will be rendered.
            // Otherwise redirect to Index.
            if (System.IO.File.Exists(Path.Combine(Directory.GetCurrentDirectory(), "Views", "Home", "Authenticated.cshtml")))
            {
                return View();
            }

            return RedirectToAction("Index");
        }
    }
}