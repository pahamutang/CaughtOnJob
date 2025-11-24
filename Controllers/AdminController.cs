using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CaughtOnJob.Data;
using CaughtOnJob.Models;

namespace CaughtOnJob.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            var jobSeekers = await _context.JobSeekers
                .Include(js => js.User)
                .ToListAsync();

            var companies = await _context.Companies
                .Include(c => c.User)
                .Include(c => c.Jobs)
                .ToListAsync();

            var jobs = await _context.Jobs
                .Include(j => j.Company)
                .Include(j => j.JobApplications)
                .OrderByDescending(j => j.PostedDate)
                .ToListAsync();

            ViewBag.JobSeekers = jobSeekers;
            ViewBag.Companies = companies;
            ViewBag.Jobs = jobs;

            // Statistics
            ViewBag.TotalJobSeekers = jobSeekers.Count;
            ViewBag.TotalCompanies = companies.Count;
            ViewBag.TotalJobs = jobs.Count;
            ViewBag.ActiveJobs = jobs.Count(j => j.Status == "Active");
            ViewBag.TotalApplications = await _context.JobApplications.CountAsync();

            return View();
        }

        #region JobSeeker Management

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteJobSeeker(int id)
        {
            var jobSeeker = await _context.JobSeekers
                .Include(js => js.User)
                .FirstOrDefaultAsync(js => js.JobSeekerId == id);

            if (jobSeeker == null)
            {
                TempData["Error"] = "Job seeker not found.";
                return RedirectToAction("Dashboard");
            }

            // Delete related applications
            var applications = await _context.JobApplications
                .Where(ja => ja.JobSeekerId == id)
                .ToListAsync();
            _context.JobApplications.RemoveRange(applications);

            // Delete job seeker
            _context.JobSeekers.Remove(jobSeeker);

            // Delete user account
            if (jobSeeker.User != null)
            {
                _context.Users.Remove(jobSeeker.User);
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Job seeker deleted successfully!";
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleJobSeekerStatus(int id)
        {
            var jobSeeker = await _context.JobSeekers
                .Include(js => js.User)
                .FirstOrDefaultAsync(js => js.JobSeekerId == id);

            if (jobSeeker == null || jobSeeker.User == null)
            {
                return Json(new { success = false, message = "Job seeker not found" });
            }

            jobSeeker.User.IsActive = !jobSeeker.User.IsActive;
            await _context.SaveChangesAsync();

            return Json(new { success = true, isActive = jobSeeker.User.IsActive });
        }

        #endregion

        #region Company Management

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCompany(int id)
        {
            var company = await _context.Companies
                .Include(c => c.User)
                .Include(c => c.Jobs)
                .ThenInclude(j => j.JobApplications)
                .FirstOrDefaultAsync(c => c.CompanyId == id);

            if (company == null)
            {
                TempData["Error"] = "Company not found.";
                return RedirectToAction("Dashboard");
            }

            // Delete all related applications for company jobs
            foreach (var job in company.Jobs)
            {
                _context.JobApplications.RemoveRange(job.JobApplications);
            }

            // Delete all jobs
            _context.Jobs.RemoveRange(company.Jobs);

            // Delete company
            _context.Companies.Remove(company);

            // Delete user account
            if (company.User != null)
            {
                _context.Users.Remove(company.User);
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Company deleted successfully!";
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleCompanyStatus(int id)
        {
            var company = await _context.Companies
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.CompanyId == id);

            if (company == null || company.User == null)
            {
                return Json(new { success = false, message = "Company not found" });
            }

            company.User.IsActive = !company.User.IsActive;
            await _context.SaveChangesAsync();

            return Json(new { success = true, isActive = company.User.IsActive });
        }

        #endregion

        #region Job Management

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteJob(int id)
        {
            var job = await _context.Jobs
                .Include(j => j.JobApplications)
                .FirstOrDefaultAsync(j => j.JobId == id);

            if (job == null)
            {
                TempData["Error"] = "Job not found.";
                return RedirectToAction("Dashboard");
            }

            // Delete all related applications
            _context.JobApplications.RemoveRange(job.JobApplications);

            // Delete job
            _context.Jobs.Remove(job);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Job deleted successfully!";
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleJobStatus(int id)
        {
            var job = await _context.Jobs.FirstOrDefaultAsync(j => j.JobId == id);

            if (job == null)
            {
                return Json(new { success = false, message = "Job not found" });
            }

            job.Status = job.Status == "Active" ? "Inactive" : "Active";
            await _context.SaveChangesAsync();

            return Json(new { success = true, status = job.Status });
        }

        #endregion
    }
}