namespace CaughtOnJob.Models.ViewModels
{
    public class CompanyDashboardViewModel
    {
        public required Company Company { get; set; }
        public required List<Job> Jobs { get; set; }
        public required List<JobApplication> RecentApplications { get; set; }
        public int ActiveJobsCount { get; set; }
        public int TotalApplicationsCount { get; set; }
        public int PendingApplicationsCount { get; set; }
        public int UnreadMessagesCount { get; set; }
    }
}
