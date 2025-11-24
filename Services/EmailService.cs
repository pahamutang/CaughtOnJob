namespace CaughtOnJob.Services
{
    public class EmailService : IEmailService
    {
        private string GetGmailComposeUrl(string toEmail, string subject, string body)
        {
            var encodedEmail = Uri.EscapeDataString(toEmail);
            var encodedSubject = Uri.EscapeDataString(subject);
            var encodedBody = Uri.EscapeDataString(body);

            return $"https://mail.google.com/mail/?view=cm&fs=1&to={encodedEmail}&su={encodedSubject}&body={encodedBody}";
        }

        public string GetApplicationAcceptedEmailUrl(string toEmail, string applicantName, string jobTitle, string companyName)
        {
            var subject = $"Congratulations! Your Application for {jobTitle} has been Accepted";
            var body = $@"Dear {applicantName},

We are pleased to inform you that your application for the position of {jobTitle} at {companyName} has been ACCEPTED!

The hiring team was impressed with your qualifications and experience. They will be reaching out to you soon with the next steps in the hiring process.

Please log in to your CaughtOnJob account to view more details and communicate with the company.

View your applications: http://localhost:5123/Jobs/MyApplications

Best regards,
The CaughtOnJob Team

© {DateTime.Now.Year} CaughtOnJob. All rights reserved.";

            return GetGmailComposeUrl(toEmail, subject, body);
        }

        public string GetApplicationRejectedEmailUrl(string toEmail, string applicantName, string jobTitle, string companyName)
        {
            var subject = $"Update on Your Application for {jobTitle}";
            var body = $@"Dear {applicantName},

Thank you for your interest in the {jobTitle} position at {companyName}.

After careful consideration, we regret to inform you that we have decided to move forward with other candidates whose qualifications more closely match our current needs.

We appreciate the time and effort you put into your application. We encourage you to continue exploring opportunities on CaughtOnJob and wish you the best in your job search.

Browse more jobs: http://localhost:5123/Jobs

Best regards,
The CaughtOnJob Team

© {DateTime.Now.Year} CaughtOnJob. All rights reserved.";

            return GetGmailComposeUrl(toEmail, subject, body);
        }
    }
}