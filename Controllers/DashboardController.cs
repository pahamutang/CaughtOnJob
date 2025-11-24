using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CaughtOnJob.Data;
using CaughtOnJob.Models;
using CaughtOnJob.Models.ViewModels;
using System.Security.Claims;

namespace CaughtOnJob.Controllers
{
    [Authorize]
    public class DashboardController(ApplicationDbContext context) : Controller
    {
        [Authorize(Roles = "JobSeeker")]
        public async Task<IActionResult> JobSeekerDashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var jobSeeker = await context.JobSeekers
                .FirstOrDefaultAsync(js => js.UserId == userId);

            if (jobSeeker == null)
            {
                return RedirectToAction("CreateProfile", "JobSeeker");
            }

            var applications = await context.JobApplications
                .Where(ja => ja.JobSeekerId == jobSeeker.JobSeekerId)
                .Include(ja => ja.Job)
                    .ThenInclude(j => j!.Company)
                .OrderByDescending(ja => ja.AppliedDate)
                .ToListAsync();

            var recentJobs = await context.Jobs
                .Where(j => j.Status == "Active")
                .Include(j => j.Company)
                .OrderByDescending(j => j.PostedDate)
                .Take(5)
                .ToListAsync();

            var viewModel = new JobSeekerDashboardViewModel
            {
                JobSeeker = jobSeeker,
                Applications = applications,
                RecentJobs = recentJobs
            };

            return View(viewModel);
        }

        [Authorize(Roles = "Company")]
        public async Task<IActionResult> CompanyDashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var company = await context.Companies
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (company == null)
            {
                return RedirectToAction("CreateProfile", "Company");
            }

            var jobs = await context.Jobs
                .Where(j => j.CompanyId == company.CompanyId)
                .Include(j => j.JobApplications)
                .OrderByDescending(j => j.PostedDate)
                .ToListAsync();

            var jobIds = jobs.Select(j => j.JobId).ToList();

            var recentApplications = await context.JobApplications
                .Where(ja => jobIds.Contains(ja.JobId))
                .Include(ja => ja.Job)
                .Include(ja => ja.JobSeeker)
                    .ThenInclude(js => js!.User)
                .OrderByDescending(ja => ja.AppliedDate)
                .Take(10)
                .ToListAsync();

            var totalApplications = await context.JobApplications
                .Where(ja => jobIds.Contains(ja.JobId))
                .CountAsync();

            var pendingApplications = await context.JobApplications
                .Where(ja => jobIds.Contains(ja.JobId) && ja.Status == "Pending")
                .CountAsync();

            var unreadMessages = await context.Messages
                .Where(m => m.ReceiverId == userId && !m.IsRead)
                .CountAsync();

            var viewModel = new CompanyDashboardViewModel
            {
                Company = company,
                Jobs = jobs,
                RecentApplications = recentApplications,
                ActiveJobsCount = jobs.Count(j => j.Status == "Active"),
                TotalApplicationsCount = totalApplications,
                PendingApplicationsCount = pendingApplications,
                UnreadMessagesCount = unreadMessages
            };

            return View(viewModel);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminDashboard()
        {
            ViewBag.TotalUsers = await context.Users.CountAsync();
            ViewBag.TotalJobs = await context.Jobs.CountAsync();
            ViewBag.TotalApplications = await context.JobApplications.CountAsync();
            ViewBag.TotalCompanies = await context.Companies.CountAsync();

            return View();
        }
    }
}