namespace CaughtOnJob.Services
{
    public interface IEmailService
    {
        string GetApplicationAcceptedEmailUrl(string toEmail, string applicantName, string jobTitle, string companyName);
        string GetApplicationRejectedEmailUrl(string toEmail, string applicantName, string jobTitle, string companyName);
    }
}