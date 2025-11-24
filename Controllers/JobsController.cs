using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CaughtOnJob.Data;
using CaughtOnJob.Models;
using System.Security.Claims;

namespace CaughtOnJob.Controllers
{
    public class JobsController(ApplicationDbContext context) : Controller
    {
        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }

public async Task<IActionResult> Index(string? search, int page = 1)
{
    int pageSize = 10;

    var query = context.Jobs
        .Where(j => j.Status == "Active") // Changed from "Open" to "Active"
        .Include(j => j.Company)
        .AsQueryable();

    if (!string.IsNullOrEmpty(search))
    {
        query = query.Where(j =>
            j.Title.Contains(search) ||
            j.Description.Contains(search));
    }

    var totalJobs = await query.CountAsync();
    var jobs = await query
        .OrderByDescending(j => j.PostedDate)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    foreach (var job in jobs)
    {
        ViewData[$"Company_{job.JobId}"] = job.Company?.CompanyName ?? "Unknown Company";
    }

    ViewBag.Search = search;
    ViewBag.CurrentPage = page;
    ViewBag.TotalPages = (int)Math.Ceiling(totalJobs / (double)pageSize);

    return View(jobs);
}

        public async Task<IActionResult> Details(int id)
        {
            var job = await context.Jobs
                .Include(j => j.Company)
                .FirstOrDefaultAsync(j => j.JobId == id);

            if (job == null)
            {
                return NotFound();
            }

            job.ViewCount++;
            await context.SaveChangesAsync();

            ViewBag.CompanyName = job.Company?.CompanyName ?? "Unknown Company";

            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = GetCurrentUserId();
                var jobSeeker = await context.JobSeekers
                    .FirstOrDefaultAsync(js => js.UserId == userId);

                if (jobSeeker != null)
                {
                    var hasApplied = await context.JobApplications
                        .AnyAsync(ja => ja.JobId == id && ja.JobSeekerId == jobSeeker.JobSeekerId);
                    ViewBag.HasApplied = hasApplied;
                }
            }

            return View(job);
        }

        // GET: Jobs/Apply/5
        [Authorize(Roles = "JobSeeker")]
        public async Task<IActionResult> Apply(int id)
        {
            var job = await context.Jobs
                .Include(j => j.Company)
                .FirstOrDefaultAsync(j => j.JobId == id);

            if (job == null)
            {
                return NotFound();
            }

            var userId = GetCurrentUserId();
            var jobSeeker = await context.JobSeekers
                .Include(js => js.User)
                .FirstOrDefaultAsync(js => js.UserId == userId);

            if (jobSeeker == null)
            {
                return RedirectToAction("CreateProfile", "JobSeeker");
            }

            var hasApplied = await context.JobApplications
                .AnyAsync(ja => ja.JobId == id && ja.JobSeekerId == jobSeeker.JobSeekerId);

            if (hasApplied)
            {
                TempData["Error"] = "You have already applied for this job.";
                return RedirectToAction("Details", new { id });
            }

            // Pre-fill application with JobSeeker data
            var application = new JobApplication
            {
                JobId = id,
                FullName = $"{jobSeeker.FirstName} {jobSeeker.LastName}".Trim(),
                Email = jobSeeker.User?.Email ?? "",
                Phone = jobSeeker.Phone
            };

            ViewBag.Job = job;
            ViewBag.CompanyName = job.Company?.CompanyName ?? "Unknown Company";
            ViewBag.HasResume = !string.IsNullOrEmpty(jobSeeker.Resume);
            ViewBag.ResumePath = jobSeeker.Resume;

            return View(application);
        }

        // POST: Jobs/Apply
        [HttpPost]
        [Authorize(Roles = "JobSeeker")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(int id, JobApplication model)
        {
            var userId = GetCurrentUserId();
            var jobSeeker = await context.JobSeekers
                .Include(js => js.User)
                .FirstOrDefaultAsync(js => js.UserId == userId);

            if (jobSeeker == null)
            {
                return RedirectToAction("CreateProfile", "JobSeeker");
            }

            // Check if user has a resume
            if (string.IsNullOrEmpty(jobSeeker.Resume))
            {
                TempData["Error"] = "Please add a resume to your profile before applying for jobs.";
                return RedirectToAction("CreateProfile", "JobSeeker");
            }

            var job = await context.Jobs
                .Include(j => j.Company)
                .FirstOrDefaultAsync(j => j.JobId == id);

            if (job == null)
            {
                return NotFound();
            }

            var hasApplied = await context.JobApplications
                .AnyAsync(ja => ja.JobId == id && ja.JobSeekerId == jobSeeker.JobSeekerId);

            if (hasApplied)
            {
                TempData["Error"] = "You have already applied for this job.";
                return RedirectToAction("Details", new { id });
            }

            // Remove validation for fields we don't need from the form
            ModelState.Remove("Resume");
            ModelState.Remove("AdditionalDocuments");
            ModelState.Remove("ResumePath");

            if (!ModelState.IsValid)
            {
                ViewBag.Job = job;
                ViewBag.CompanyName = job.Company?.CompanyName ?? "Unknown Company";
                ViewBag.HasResume = !string.IsNullOrEmpty(jobSeeker.Resume);
                ViewBag.ResumePath = jobSeeker.Resume;
                return View(model);
            }

            var application = new JobApplication
            {
                JobId = id,
                JobSeekerId = jobSeeker.JobSeekerId,
                FullName = model.FullName,
                Email = model.Email,
                Phone = model.Phone,
                CoverLetter = model.CoverLetter,
                ResumePath = jobSeeker.Resume, // Use resume from profile
                AppliedDate = DateTime.UtcNow,
                Status = "Pending"
            };

            context.JobApplications.Add(application);
            await context.SaveChangesAsync();

            TempData["Success"] = "Your application has been submitted successfully!";
            return RedirectToAction("MyApplications");
        }

        [Authorize(Roles = "JobSeeker")]
        public async Task<IActionResult> MyApplications()
        {
            var userId = GetCurrentUserId();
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

            foreach (var app in applications)
            {
                ViewData[$"Job_{app.ApplicationId}"] = app.Job;
                ViewData[$"Company_{app.ApplicationId}"] = app.Job?.Company?.CompanyName ?? "Unknown Company";
            }

            return View(applications);
        }

        [HttpPost]
        [Authorize(Roles = "JobSeeker")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> WithdrawApplication(int id)
        {
            var userId = GetCurrentUserId();
            var jobSeeker = await context.JobSeekers
                .FirstOrDefaultAsync(js => js.UserId == userId);

            if (jobSeeker == null)
            {
                return Forbid();
            }

            var application = await context.JobApplications
                .FirstOrDefaultAsync(ja => ja.ApplicationId == id && ja.JobSeekerId == jobSeeker.JobSeekerId);

            if (application == null)
            {
                return NotFound();
            }

            if (!application.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase) &&
                !application.Status.Equals("Reviewed", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Warning"] = "Cannot withdraw application with current status.";
                return RedirectToAction("MyApplications");
            }

            application.Status = "Withdrawn";
            await context.SaveChangesAsync();

            TempData["Success"] = "Application withdrawn successfully.";
            return RedirectToAction("MyApplications");
        }
    }
}
