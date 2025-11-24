namespace CaughtOnJob.Models.ViewModels
{
    public class JobApplicationDetailsViewModel
    {
        public required JobApplication Application { get; set; }
        public required JobSeeker JobSeeker { get; set; }
        public required Job Job { get; set; }
        public required Company Company { get; set; }
        public required List<Message> Messages { get; set; }
    }
}
