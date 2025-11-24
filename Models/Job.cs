using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CaughtOnJob.Models
{
    public class Job
    {
        [Key]
        public int JobId { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        public string? Requirements { get; set; }

        public string Location { get; set; } = string.Empty;

        public string? JobType { get; set; }

        public string? Category { get; set; }

        public string? SalaryRange { get; set; }

        public decimal Salary { get; set; }

        public string Status { get; set; } = "Active";

        public DateTime PostedDate { get; set; } = DateTime.UtcNow;

        public DateTime? Deadline { get; set; }

        public int ViewCount { get; set; } = 0;

        [Required]
        public int CompanyId { get; set; }

        [ForeignKey(nameof(CompanyId))]
        public virtual Company? Company { get; set; }

        public virtual ICollection<JobApplication> JobApplications { get; set; } = [];
    }
}