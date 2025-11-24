using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CaughtOnJob.Data;
using CaughtOnJob.Models;
using System.Security.Claims;

namespace CaughtOnJob.Controllers
{
    [Authorize(Roles = "JobSeeker")]
    public class JobSeekerController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment) : Controller
    {
        private const long MaxResumeSize = 5 * 1024 * 1024; // 5MB
        private const long MaxProfilePictureSize = 2 * 1024 * 1024; // 2MB
        private readonly string[] AllowedResumeExtensions = { ".pdf", ".doc", ".docx" };
        private readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png" };

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> CreateProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Check if user is authenticated
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var jobSeeker = await context.JobSeekers.FirstOrDefaultAsync(js => js.UserId == userId);

            if (jobSeeker == null)
            {
                // Create a new JobSeeker record if it doesn't exist
                jobSeeker = new JobSeeker
                {
                    UserId = userId,
                    FirstName = "",
                    LastName = "",
                    Phone = "",
                    Address = ""
                };
                context.JobSeekers.Add(jobSeeker);
                await context.SaveChangesAsync();
            }

            return View(jobSeeker);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProfile(JobSeeker model, IFormFile? ResumeFile, IFormFile? ProfilePictureFile)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
    
            // Check if user is authenticated
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var jobSeeker = await context.JobSeekers.FirstOrDefaultAsync(js => js.UserId == userId);

            if (jobSeeker == null)
            {
                return NotFound();
            }
            // Remove validation errors for properties that aren't part of the form or come from context
            ModelState.Remove("JobSeekerId"); // Auto-generated primary key
            ModelState.Remove("UserId"); // UserId comes from authenticated user, not form
            ModelState.Remove("ResumeFile"); // File upload, not model property
            ModelState.Remove("ProfilePictureFile"); // File upload, not model property
            ModelState.Remove("User"); // Navigation property
            ModelState.Remove("JobApplications"); // Navigation property
            ModelState.Remove("Resume"); // Path stored from file upload
            ModelState.Remove("ProfilePicture"); // Path stored from file upload

            // Handle Resume Upload
            if (ResumeFile != null && ResumeFile.Length > 0)
            {
                var resumeValidation = ValidateFile(ResumeFile, MaxResumeSize, AllowedResumeExtensions, "Resume");
                if (!string.IsNullOrEmpty(resumeValidation))
                {
                    TempData["Error"] = resumeValidation;
                    return View(jobSeeker);
                }

                try
                {
                    var resumePath = await SaveFileAsync(ResumeFile, "resumes");

                    // Delete old resume if exists
                    if (!string.IsNullOrEmpty(jobSeeker.Resume))
                    {
                        DeleteFile(jobSeeker.Resume);
                    }

                    jobSeeker.Resume = resumePath;
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"Error uploading resume: {ex.Message}";
                    return View(jobSeeker);
                }
            }

            // Handle Profile Picture Upload
            if (ProfilePictureFile != null && ProfilePictureFile.Length > 0)
            {
                var pictureValidation = ValidateFile(ProfilePictureFile, MaxProfilePictureSize, AllowedImageExtensions, "Profile picture");
                if (!string.IsNullOrEmpty(pictureValidation))
                {
                    TempData["Error"] = pictureValidation;
                    return View(jobSeeker);
                }

                try
                {
                    var picturePath = await SaveFileAsync(ProfilePictureFile, "profile-pictures");

                    // Delete old profile picture if exists
                    if (!string.IsNullOrEmpty(jobSeeker.ProfilePicture))
                    {
                        DeleteFile(jobSeeker.ProfilePicture);
                    }

                    jobSeeker.ProfilePicture = picturePath;
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"Error uploading profile picture: {ex.Message}";
                    return View(jobSeeker);
                }
            }

            // Check if ModelState is valid after our custom validations
            if (!ModelState.IsValid)
            {
                return View(jobSeeker);
            }

            // Update all profile fields
            jobSeeker.FirstName = model.FirstName;
            jobSeeker.LastName = model.LastName;
            jobSeeker.Phone = model.Phone;
            jobSeeker.Address = model.Address;
            jobSeeker.DateOfBirth = model.DateOfBirth;
            jobSeeker.Summary = model.Summary;
            jobSeeker.Skills = model.Skills;
            jobSeeker.Education = model.Education;
            jobSeeker.Experience = model.Experience;
            jobSeeker.Certifications = model.Certifications;
            jobSeeker.Languages = model.Languages;
            jobSeeker.LinkedInUrl = model.LinkedInUrl;
            jobSeeker.PortfolioUrl = model.PortfolioUrl;
            jobSeeker.JobPreferences = model.JobPreferences;
            jobSeeker.ExpectedSalary = model.ExpectedSalary;
            jobSeeker.AvailabilityDate = model.AvailabilityDate;

            try
            {
                context.JobSeekers.Update(jobSeeker);
                await context.SaveChangesAsync();

                TempData["Success"] = "Profile updated successfully!";
                return RedirectToAction("JobSeekerDashboard", "Dashboard");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error saving profile: {ex.Message}";
                return View(jobSeeker);
            }
        }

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
    }
}
