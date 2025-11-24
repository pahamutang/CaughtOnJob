using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CaughtOnJob.Models
{
    public class JobApplication
    {
        [Key]
        public int ApplicationId { get; set; }

        [Required]
        public int JobId { get; set; }

        [Required]
        public int JobSeekerId { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? CoverLetter { get; set; }

        [StringLength(500)]
        public string? ResumePath { get; set; }

        [NotMapped]
        public IFormFile? Resume { get; set; }

        [NotMapped]
        public List<IFormFile>? AdditionalDocuments { get; set; }

        [Required]
        public DateTime AppliedDate { get; set; } = DateTime.UtcNow;

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Pending";

        [StringLength(1000)]
        public string? Notes { get; set; }

        // Navigation properties
        [ForeignKey("JobId")]
        public virtual Job? Job { get; set; }

        [ForeignKey("JobSeekerId")]
        public virtual JobSeeker? JobSeeker { get; set; }

        public virtual ICollection<Message> Messages { get; set; } = new List<Message>();
    }
}