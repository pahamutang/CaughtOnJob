namespace CaughtOnJob.Models.ViewModels
{
    public class JobSeekerDashboardViewModel
    {
        public required JobSeeker JobSeeker { get; set; }
        public required List<JobApplication> Applications { get; set; }
        public required List<Job> RecentJobs { get; set; }
    }
}