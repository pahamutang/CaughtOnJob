using CaughtOnJob.Models;
using System.ComponentModel.DataAnnotations;

public class Company
{
    [Key]
    public int CompanyId { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Company name is required")]
    public string CompanyName { get; set; } = string.Empty;

    public string? Industry { get; set; }
    public string? Description { get; set; }

    [Required(ErrorMessage = "Contact person is required")]
    public string ContactPerson { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email address is required")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required")]
    [Phone(ErrorMessage = "Please enter a valid phone number")]
    public string Phone { get; set; } = string.Empty;

    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }
    public string? ZipCode { get; set; }
    public string? Website { get; set; }
    public string? Logo { get; set; }
    public string? LinkedInUrl { get; set; }
    public int? FoundedYear { get; set; }
    public string? CompanySize { get; set; }
    public string? Benefits { get; set; }
    public string? Culture { get; set; }

    // Navigation properties
    public virtual ApplicationUser? User { get; set; }
    public virtual ICollection<Job> Jobs { get; set; } = new List<Job>();
}