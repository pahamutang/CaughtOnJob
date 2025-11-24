using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace CaughtOnJob.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Custom properties only
        public string UserType { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual JobSeeker? JobSeeker { get; set; }
        public virtual Company? Company { get; set; }
    }
}