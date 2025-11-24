using CaughtOnJob.Models;
using System.ComponentModel.DataAnnotations;

public class JobSeeker
{
    [Key]
    public int JobSeekerId { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required(ErrorMessage = "First name is required")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required")]
    [Phone(ErrorMessage = "Please enter a valid phone number")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Address is required")]
    public string Address { get; set; } = string.Empty;

    public string? ProfilePicture { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Summary { get; set; }
    public string? LinkedInUrl { get; set; }
    public string? PortfolioUrl { get; set; }
    public string? Languages { get; set; }
    public string? Certifications { get; set; }
    public string? JobPreferences { get; set; }
    public decimal? ExpectedSalary { get; set; }
    public DateTime? AvailabilityDate { get; set; }

    public string? Education { get; set; }
    public string? Experience { get; set; }
    public string? Skills { get; set; }
    public string? Resume { get; set; }

    // Navigation properties
    public virtual ApplicationUser? User { get; set; }
    public virtual ICollection<JobApplication> JobApplications { get; set; } = new List<JobApplication>();
}
