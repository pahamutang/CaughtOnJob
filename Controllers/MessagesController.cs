using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CaughtOnJob.Data;
using CaughtOnJob.Models;
using System.Security.Claims;

namespace CaughtOnJob.Controllers
{
    [Authorize]
    public class MessagesController(ApplicationDbContext context) : Controller
    {
        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }

        [HttpGet]
        public async Task<IActionResult> Inbox()
        {
            var userId = GetCurrentUserId();

            var messages = await context.Messages
                .Where(m => m.ReceiverId == userId)
                .Include(m => m.Sender)
                .Include(m => m.JobApplication)
                    .ThenInclude(ja => ja!.Job)
                .OrderByDescending(m => m.SentDate)
                .ToListAsync();

            return View(messages);
        }

        [HttpGet]
        public async Task<IActionResult> Sent()
        {
            var userId = GetCurrentUserId();

            var messages = await context.Messages
                .Where(m => m.SenderId == userId)
                .Include(m => m.Receiver)
                .Include(m => m.JobApplication)
                    .ThenInclude(ja => ja!.Job)
                .OrderByDescending(m => m.SentDate)
                .ToListAsync();

            return View(messages);
        }

        [HttpGet]
        public async Task<IActionResult> Conversation(int applicationId)
        {
            var userId = GetCurrentUserId();

            var application = await context.JobApplications
                .Include(ja => ja.Job)
                    .ThenInclude(j => j!.Company)
                .Include(ja => ja.JobSeeker)
                    .ThenInclude(js => js!.User)
                .FirstOrDefaultAsync(ja => ja.ApplicationId == applicationId);

            if (application == null)
            {
                return NotFound();
            }

            // Check if user is involved in this application
            var isCompany = User.IsInRole("Company") && application.Job?.Company?.UserId == userId;
            var isJobSeeker = User.IsInRole("JobSeeker") && application.JobSeeker?.UserId == userId;

            if (!isCompany && !isJobSeeker)
            {
                return Forbid();
            }

            var messages = await context.Messages
                .Where(m => m.JobApplicationId == applicationId)
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .OrderBy(m => m.SentDate)
                .ToListAsync();

            // Mark messages as read if current user is the receiver
            foreach (var message in messages.Where(m => m.ReceiverId == userId && !m.IsRead))
            {
                message.IsRead = true;
            }
            await context.SaveChangesAsync();

            ViewBag.Application = application;
            ViewBag.IsCompany = isCompany;

            return View(messages);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var userId = GetCurrentUserId();

            var message = await context.Messages
                .FirstOrDefaultAsync(m => m.MessageId == id && m.ReceiverId == userId);

            if (message == null)
            {
                return Json(new { success = false, message = "Message not found" });
            }

            message.IsRead = true;
            await context.SaveChangesAsync();

            return Json(new { success = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reply(int applicationId, string subject, string content)
        {
            var userId = GetCurrentUserId();

            var application = await context.JobApplications
                .Include(ja => ja.Job)
                    .ThenInclude(j => j!.Company)
                .Include(ja => ja.JobSeeker)
                .FirstOrDefaultAsync(ja => ja.ApplicationId == applicationId);

            if (application == null)
            {
                return Json(new { success = false, message = "Application not found" });
            }

            // Determine receiver based on sender role
            string receiverId;
            var isCompany = User.IsInRole("Company") && application.Job?.Company?.UserId == userId;
            var isJobSeeker = User.IsInRole("JobSeeker") && application.JobSeeker?.UserId == userId;

            if (isCompany)
            {
                receiverId = application.JobSeeker!.UserId;
            }
            else if (isJobSeeker)
            {
                receiverId = application.Job!.Company!.UserId;
            }
            else
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            var message = new Message
            {
                SenderId = userId,
                ReceiverId = receiverId,
                JobApplicationId = applicationId,
                Subject = subject,
                Content = content,
                SentDate = DateTime.UtcNow,
                IsRead = false
            };

            context.Messages.Add(message);
            await context.SaveChangesAsync();

            return Json(new { success = true });
        }
    }
}
