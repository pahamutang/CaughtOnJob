using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CaughtOnJob.Data;
using CaughtOnJob.Models;
using CaughtOnJob.Models.ViewModels;
using CaughtOnJob.Services;
using System.Security.Claims;

namespace CaughtOnJob.Controllers
{
    [Authorize(Roles = "Company")]
    public class CompanyController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment, IEmailService emailService) : Controller
    {
        private const long MaxLogoSize = 2 * 1024 * 1024; // 2MB
        private readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".svg" };

        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }

        private async Task<Company?> GetCurrentCompany()
        {
            var userId = GetCurrentUserId();
            return await context.Companies.FirstOrDefaultAsync(c => c.UserId == userId);
        }
        
        

        #region Profile Management

        [HttpGet]
        public async Task<IActionResult> CreateProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var company = await context.Companies.FirstOrDefaultAsync(c => c.UserId == userId);

            if (company == null)
            {
                return NotFound();
            }

            return View(company);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProfile(Company model, IFormFile? LogoFile)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var company = await context.Companies.FirstOrDefaultAsync(c => c.UserId == userId);

            if (company == null)
            {
                return NotFound();
            }

            // Remove validation errors for properties that aren't part of the form or come from context
            ModelState.Remove("CompanyId");
            ModelState.Remove("UserId");
            ModelState.Remove("LogoFile");
            ModelState.Remove("User");
            ModelState.Remove("Jobs");
            ModelState.Remove("Logo");

            // Handle Logo Upload
            if (LogoFile != null && LogoFile.Length > 0)
            {
                var logoValidation = ValidateFile(LogoFile, MaxLogoSize, AllowedImageExtensions, "Logo");
                if (!string.IsNullOrEmpty(logoValidation))
                {
                    TempData["Error"] = logoValidation;
                    return View(company);
                }

                try
                {
                    var logoPath = await SaveFileAsync(LogoFile, "logos");

                    // Delete old logo if exists
                    if (!string.IsNullOrEmpty(company.Logo))
                    {
                        DeleteFile(company.Logo);
                    }

                    company.Logo = logoPath;
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"Error uploading logo: {ex.Message}";
                    return View(company);
                }
            }

            // Check if ModelState is valid after our custom validations
            if (!ModelState.IsValid)
            {
                return View(company);
            }

            // Update all profile fields
            company.CompanyName = model.CompanyName;
            company.ContactPerson = model.ContactPerson;
            company.Email = model.Email;
            company.Phone = model.Phone;
            company.Address = model.Address;
            company.City = model.City;
            company.State = model.State;
            company.Country = model.Country;
            company.ZipCode = model.ZipCode;
            company.Description = model.Description;
            company.Industry = model.Industry;
            company.Website = model.Website;
            company.LinkedInUrl = model.LinkedInUrl;
            company.FoundedYear = model.FoundedYear;
            company.CompanySize = model.CompanySize;
            company.Benefits = model.Benefits;
            company.Culture = model.Culture;

            try
            {
                context.Companies.Update(company);
                await context.SaveChangesAsync();

                TempData["Success"] = "Company profile updated successfully!";
                return RedirectToAction("CompanyDashboard", "Dashboard");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error saving profile: {ex.Message}";
                return View(company);
            }
        }

        #endregion
#region Job Management

[HttpGet]
public IActionResult PostJob()
{
    return View();
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> PostJob(Job model)
{
    var company = await GetCurrentCompany();
    if (company == null)
    {
        return RedirectToAction("CreateProfile");
    }

    ModelState.Remove("JobId");
    ModelState.Remove("CompanyId");
    ModelState.Remove("Company");
    ModelState.Remove("JobApplications");

    if (!ModelState.IsValid)
    {
        return View(model);
    }

    var job = new Job
    {
        Title = model.Title,
        Description = model.Description,
        Requirements = model.Requirements,
        Location = model.Location,
        JobType = model.JobType,
        Category = model.Category,
        SalaryRange = model.SalaryRange,
        Salary = model.Salary,
        Deadline = model.Deadline,
        Status = "Active",
        PostedDate = DateTime.UtcNow,
        CompanyId = company.CompanyId
    };

    context.Jobs.Add(job);
    await context.SaveChangesAsync();

    TempData["Success"] = "Job posted successfully!";
    return RedirectToAction("MyJobs");
}

[HttpGet]
public async Task<IActionResult> MyJobs()
{
    var company = await GetCurrentCompany();
    if (company == null)
    {
        return RedirectToAction("CreateProfile");
    }

    var jobs = await context.Jobs
        .Where(j => j.CompanyId == company.CompanyId)
        .Include(j => j.JobApplications)
        .OrderByDescending(j => j.PostedDate)
        .ToListAsync();

    return View(jobs);
}

[HttpGet]
public async Task<IActionResult> EditJob(int id)
{
    var company = await GetCurrentCompany();
    if (company == null)
    {
        return RedirectToAction("CreateProfile");
    }

    var job = await context.Jobs
        .FirstOrDefaultAsync(j => j.JobId == id && j.CompanyId == company.CompanyId);

    if (job == null)
    {
        TempData["Error"] = "Job not found or you don't have permission to edit it.";
        return RedirectToAction("MyJobs");
    }

    return View(job);
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> EditJob(int id, Job model)
{
    var company = await GetCurrentCompany();
    if (company == null)
    {
        return RedirectToAction("CreateProfile");
    }

    var job = await context.Jobs
        .FirstOrDefaultAsync(j => j.JobId == id && j.CompanyId == company.CompanyId);

    if (job == null)
    {
        TempData["Error"] = "Job not found or you don't have permission to edit it.";
        return RedirectToAction("MyJobs");
    }

    ModelState.Remove("JobId");
    ModelState.Remove("CompanyId");
    ModelState.Remove("Company");
    ModelState.Remove("JobApplications");

    if (!ModelState.IsValid)
    {
        return View(job);
    }

    job.Title = model.Title;
    job.Description = model.Description;
    job.Requirements = model.Requirements;
    job.Location = model.Location;
    job.JobType = model.JobType;
    job.Category = model.Category;
    job.SalaryRange = model.SalaryRange;
    job.Salary = model.Salary;
    job.Deadline = model.Deadline;
    job.Status = model.Status;

    context.Jobs.Update(job);
    await context.SaveChangesAsync();

    TempData["Success"] = "Job updated successfully!";
    return RedirectToAction("MyJobs");
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> ToggleJobStatus(int id)
{
    var company = await GetCurrentCompany();
    if (company == null)
    {
        return Json(new { success = false, message = "Company not found" });
    }

    var job = await context.Jobs
        .FirstOrDefaultAsync(j => j.JobId == id && j.CompanyId == company.CompanyId);

    if (job == null)
    {
        return Json(new { success = false, message = "Job not found" });
    }

    job.Status = job.Status == "Active" ? "Inactive" : "Active";
    await context.SaveChangesAsync();

    return Json(new { success = true, status = job.Status });
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> DeleteJob(int id)
{
    var company = await GetCurrentCompany();
    if (company == null)
    {
        return RedirectToAction("CreateProfile");
    }

    var job = await context.Jobs
        .FirstOrDefaultAsync(j => j.JobId == id && j.CompanyId == company.CompanyId);

    if (job == null)
    {
        TempData["Error"] = "Job not found or you don't have permission to delete it.";
        return RedirectToAction("MyJobs");
    }

    context.Jobs.Remove(job);
    await context.SaveChangesAsync();

    TempData["Success"] = "Job deleted successfully!";
    return RedirectToAction("MyJobs");
}

#endregion

    

        #region Application Management

        [HttpGet]
        public async Task<IActionResult> ViewApplications(int id)
        {
            var company = await GetCurrentCompany();
            if (company == null)
            {
                return RedirectToAction("CreateProfile");
            }

            var job = await context.Jobs
                .Include(j => j.Company)
                .Include(j => j.JobApplications)
                .ThenInclude(ja => ja.JobSeeker)
                .ThenInclude(js => js!.User)
                .FirstOrDefaultAsync(j => j.JobId == id && j.CompanyId == company.CompanyId);

            if (job == null)
            {
                return NotFound();
            }

            ViewBag.Job = job;
            return View(job.JobApplications.OrderByDescending(ja => ja.AppliedDate).ToList());
        }
        

        [HttpGet]
        public async Task<IActionResult> ApplicationDetails(int id)
        {
            var company = await GetCurrentCompany();
            if (company == null)
            {
                return RedirectToAction("CreateProfile");
            }

            var application = await context.JobApplications
                .Include(a => a.JobSeeker)
                .ThenInclude(js => js!.User)
                .Include(a => a.Job)
                .FirstOrDefaultAsync(a => a.ApplicationId == id && a.Job!.CompanyId == company.CompanyId);

            if (application == null)
            {
                TempData["Error"] = "Application not found or you don't have permission to view it.";
                return RedirectToAction("CompanyDashboard", "Dashboard");
            }

            return View(application);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateApplicationStatus(int applicationId, string status)
        {
            var company = await GetCurrentCompany();
            if (company == null)
            {
                return RedirectToAction("CreateProfile");
            }

            var application = await context.JobApplications
                .Include(a => a.Job)
                .Include(a => a.JobSeeker)
                .ThenInclude(js => js!.User)
                .FirstOrDefaultAsync(a => a.ApplicationId == applicationId && a.Job!.CompanyId == company.CompanyId);

            if (application == null)
            {
                TempData["Error"] = "Application not found.";
                return RedirectToAction("CompanyDashboard", "Dashboard");
            }

            application.Status = status;
            await context.SaveChangesAsync();

            // Redirect to Gmail with pre-filled email
            if (application.JobSeeker?.User?.Email != null && application.Job != null)
            {
                var applicantName = $"{application.JobSeeker.FirstName} {application.JobSeeker.LastName}".Trim();
                var jobTitle = application.Job.Title;
                var companyName = company.CompanyName ?? "Our Company";
                string gmailUrl = "";

                if (status.Equals("Accepted", StringComparison.OrdinalIgnoreCase))
                {
                    gmailUrl = emailService.GetApplicationAcceptedEmailUrl(
                        application.JobSeeker.User.Email,
                        applicantName,
                        jobTitle,
                        companyName
                    );
                }
                else if (status.Equals("Rejected", StringComparison.OrdinalIgnoreCase))
                {
                    gmailUrl = emailService.GetApplicationRejectedEmailUrl(
                        application.JobSeeker.User.Email,
                        applicantName,
                        jobTitle,
                        companyName
                    );
                }

                // Open Gmail in new tab and stay on current page
                if (!string.IsNullOrEmpty(gmailUrl))
                {
                    TempData["Success"] = $"Application status updated to {status}! Opening email client...";
                    TempData["GmailUrl"] = gmailUrl;
                    return RedirectToAction("ApplicationDetails", new { id = applicationId });
                }
            }

            TempData["Success"] = $"Application status updated to {status}!";
            return RedirectToAction("ApplicationDetails", new { id = applicationId });
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateApplicationNotes(int id, string notes)
        {
            var company = await GetCurrentCompany();
            if (company == null)
            {
                return Json(new { success = false, message = "Company not found" });
            }

            var application = await context.JobApplications
                .Include(ja => ja.Job)
                .FirstOrDefaultAsync(ja => ja.ApplicationId == id);

            if (application == null || application.Job?.CompanyId != company.CompanyId)
            {
                return Json(new { success = false, message = "Application not found" });
            }

            application.Notes = notes;
            await context.SaveChangesAsync();

            return Json(new { success = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendMessage(int applicationId, string subject, string content)
        {
            var company = await GetCurrentCompany();
            if (company == null)
            {
                return Json(new { success = false, message = "Company not found" });
            }

            var application = await context.JobApplications
                .Include(ja => ja.Job)
                .Include(ja => ja.JobSeeker)
                .FirstOrDefaultAsync(ja => ja.ApplicationId == applicationId);

            if (application == null || application.Job?.CompanyId != company.CompanyId)
            {
                return Json(new { success = false, message = "Application not found" });
            }

            var message = new Message
            {
                SenderId = GetCurrentUserId(),
                ReceiverId = application.JobSeeker!.UserId,
                JobApplicationId = applicationId,
                Subject = subject,
                Content = content,
                SentDate = DateTime.UtcNow,
                IsRead = false
            };

            context.Messages.Add(message);
            await context.SaveChangesAsync();

            TempData["Success"] = "Message sent successfully!";
            return Json(new { success = true });
        }

        #endregion

        #region File Management

        private string? ValidateFile(IFormFile file, long maxSize, string[] allowedExtensions, string fileType)
        {
            if (file.Length > maxSize)
            {
                return $"{fileType} size must not exceed {maxSize / (1024 * 1024)}MB";
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
            {
                return $"{fileType} must be one of the following types: {string.Join(", ", allowedExtensions)}";
            }

            return null;
        }

        private async Task<string> SaveFileAsync(IFormFile file, string folder)
        {
            // Create uploads directory structure if it doesn't exist
            var uploadsPath = Path.Combine(webHostEnvironment.WebRootPath, "uploads", folder);
            Directory.CreateDirectory(uploadsPath);

            // Generate unique filename
            var fileExtension = Path.GetExtension(file.FileName);
            var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
            var filePath = Path.Combine(uploadsPath, uniqueFileName);

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Return relative path for database storage
            return $"/uploads/{folder}/{uniqueFileName}";
        }

        private void DeleteFile(string filePath)
        {
            try
            {
                if (!string.IsNullOrEmpty(filePath))
                {
                    var fullPath = Path.Combine(webHostEnvironment.WebRootPath, filePath.TrimStart('/'));
                    if (System.IO.File.Exists(fullPath))
                    {
                        System.IO.File.Delete(fullPath);
                    }
                }
            }
            catch
            {
                // Silently fail if file deletion fails
            }
        }

        #endregion
    }
}
