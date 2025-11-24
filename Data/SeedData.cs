using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;
using CaughtOnJob.Models;
using Microsoft.EntityFrameworkCore;

namespace CaughtOnJob.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var context = services.GetRequiredService<ApplicationDbContext>();

            string[] roles = new[] { "JobSeeker", "Company", "Admin" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Create default admin
            var adminEmail = "admin@caughtonjob.local";
            var admin = await userManager.FindByEmailAsync(adminEmail);
            if (admin == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = "admin",
                    Email = adminEmail,
                    EmailConfirmed = true,
                    UserType = "Admin",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(adminUser, "admin@caughtonjob.local");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Create multiple JobSeekers
            var jobSeekers = new List<(string email, string username, string firstName, string lastName, JobSeeker? profile)>();
            
            // JobSeeker 1
            var jobSeeker1Email = "john.doe@example.com";
            var jobSeeker1User = await userManager.FindByEmailAsync(jobSeeker1Email);
            JobSeeker? jobSeeker1 = null;
            if (jobSeeker1User == null)
            {
                var seeker1 = new ApplicationUser
                {
                    UserName = "johndoe",
                    Email = jobSeeker1Email,
                    EmailConfirmed = true,
                    UserType = "JobSeeker",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(seeker1, "john.doe@example.com");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(seeker1, "JobSeeker");

                    jobSeeker1 = new JobSeeker
                    {
                        UserId = seeker1.Id,
                        FirstName = "John",
                        LastName = "Doe",
                        Phone = "+1 (555) 123-4567",
                        Address = "123 Main Street, Apt 4B",
                        DateOfBirth = new DateTime(1995, 6, 15),
                        Summary = "Passionate software developer with 5 years of experience in full-stack development.",
                        Skills = "C#, ASP.NET Core, JavaScript, React, SQL Server, Azure, Git",
                        Education = "Bachelor of Science in Computer Science - UC Berkeley (2013-2017)",
                        Experience = "Senior Software Developer - Tech Solutions Inc. (2020-Present)",
                        JobPreferences = "Remote",
                        ExpectedSalary = 95000,
                        AvailabilityDate = DateTime.UtcNow.AddDays(30)
                    };
                    context.JobSeekers.Add(jobSeeker1);
                    await context.SaveChangesAsync();
                }
            }
            else
            {
                jobSeeker1 = await context.JobSeekers.FirstOrDefaultAsync(js => js.UserId == jobSeeker1User.Id);
            }
            jobSeekers.Add((jobSeeker1Email, "johndoe", "John", "Doe", jobSeeker1));

            // JobSeeker 2
            var jobSeeker2Email = "jane.smith@example.com";
            var jobSeeker2User = await userManager.FindByEmailAsync(jobSeeker2Email);
            JobSeeker? jobSeeker2 = null;
            if (jobSeeker2User == null)
            {
                var seeker2 = new ApplicationUser
                {
                    UserName = "janesmith",
                    Email = jobSeeker2Email,
                    EmailConfirmed = true,
                    UserType = "JobSeeker",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(seeker2, "JobSeeker@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(seeker2, "JobSeeker");

                    jobSeeker2 = new JobSeeker
                    {
                        UserId = seeker2.Id,
                        FirstName = "Jane",
                        LastName = "Smith",
                        Phone = "+1 (555) 234-5678",
                        Address = "456 Oak Avenue",
                        DateOfBirth = new DateTime(1992, 3, 22),
                        Summary = "Marketing specialist with expertise in digital marketing and content strategy.",
                        Skills = "SEO, Content Marketing, Google Analytics, Social Media, Adobe Creative Suite",
                        Education = "MBA in Marketing - Stanford University (2014-2016)",
                        Experience = "Marketing Manager - Digital Dynamics (2018-Present)",
                        JobPreferences = "Hybrid",
                        ExpectedSalary = 85000,
                        AvailabilityDate = DateTime.UtcNow.AddDays(14)
                    };
                    context.JobSeekers.Add(jobSeeker2);
                    await context.SaveChangesAsync();
                }
            }
            else
            {
                jobSeeker2 = await context.JobSeekers.FirstOrDefaultAsync(js => js.UserId == jobSeeker2User.Id);
            }
            jobSeekers.Add((jobSeeker2Email, "janesmith", "Jane", "Smith", jobSeeker2));

            // JobSeeker 3
            var jobSeeker3Email = "michael.chen@example.com";
            var jobSeeker3User = await userManager.FindByEmailAsync(jobSeeker3Email);
            JobSeeker? jobSeeker3 = null;
            if (jobSeeker3User == null)
            {
                var seeker3 = new ApplicationUser
                {
                    UserName = "michaelchen",
                    Email = jobSeeker3Email,
                    EmailConfirmed = true,
                    UserType = "JobSeeker",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(seeker3, "JobSeeker@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(seeker3, "JobSeeker");

                    jobSeeker3 = new JobSeeker
                    {
                        UserId = seeker3.Id,
                        FirstName = "Michael",
                        LastName = "Chen",
                        Phone = "+1 (555) 345-6789",
                        Address = "789 Pine Street",
                        DateOfBirth = new DateTime(1998, 11, 8),
                        Summary = "Recent graduate with strong foundation in data science and machine learning.",
                        Skills = "Python, R, TensorFlow, SQL, Data Visualization, Statistical Analysis",
                        Education = "MS in Data Science - MIT (2020-2022)",
                        Experience = "Data Science Intern - Analytics Corp (Summer 2021)",
                        JobPreferences = "On-site",
                        ExpectedSalary = 75000,
                        AvailabilityDate = DateTime.UtcNow.AddDays(7)
                    };
                    context.JobSeekers.Add(jobSeeker3);
                    await context.SaveChangesAsync();
                }
            }
            else
            {
                jobSeeker3 = await context.JobSeekers.FirstOrDefaultAsync(js => js.UserId == jobSeeker3User.Id);
            }
            jobSeekers.Add((jobSeeker3Email, "michaelchen", "Michael", "Chen", jobSeeker3));

            // Create multiple Companies
            var companies = new List<Company?>();

            // Company 1 - TechCorp
            var company1Email = "hr@techcorp.com";
            var company1User = await userManager.FindByEmailAsync(company1Email);
            Company? company1 = null;
            if (company1User == null)
            {
                var corp1 = new ApplicationUser
                {
                    UserName = "techcorp",
                    Email = company1Email,
                    EmailConfirmed = true,
                    UserType = "Company",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(corp1, "hr@techcorp.com");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(corp1, "Company");

                    company1 = new Company
                    {
                        UserId = corp1.Id,
                        CompanyName = "TechCorp Solutions",
                        Industry = "Technology",
                        Description = "Leading software development company specializing in enterprise solutions.",
                        ContactPerson = "Sarah Johnson",
                        Email = company1Email,
                        Phone = "+1 (555) 987-6543",
                        Address = "456 Innovation Drive, Suite 200",
                        City = "San Francisco",
                        State = "California",
                        Country = "United States",
                        ZipCode = "94102",
                        Website = "https://www.techcorpsolutions.com",
                        FoundedYear = 2015,
                        CompanySize = "51-200"
                    };
                    context.Companies.Add(company1);
                    await context.SaveChangesAsync();
                }
            }
            else
            {
                company1 = await context.Companies.FirstOrDefaultAsync(c => c.UserId == company1User.Id);
            }
            companies.Add(company1);

            // Company 2 - Creative Agency
            var company2Email = "hiring@creativeagency.com";
            var company2User = await userManager.FindByEmailAsync(company2Email);
            Company? company2 = null;
            if (company2User == null)
            {
                var corp2 = new ApplicationUser
                {
                    UserName = "creativeagency",
                    Email = company2Email,
                    EmailConfirmed = true,
                    UserType = "Company",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(corp2, "Company@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(corp2, "Company");

                    company2 = new Company
                    {
                        UserId = corp2.Id,
                        CompanyName = "Creative Agency Pro",
                        Industry = "Marketing & Advertising",
                        Description = "Full-service creative agency delivering innovative marketing solutions.",
                        ContactPerson = "David Martinez",
                        Email = company2Email,
                        Phone = "+1 (555) 876-5432",
                        Address = "123 Creative Boulevard",
                        City = "New York",
                        State = "New York",
                        Country = "United States",
                        ZipCode = "10001",
                        Website = "https://www.creativeagencypro.com",
                        FoundedYear = 2010,
                        CompanySize = "11-50"
                    };
                    context.Companies.Add(company2);
                    await context.SaveChangesAsync();
                }
            }
            else
            {
                company2 = await context.Companies.FirstOrDefaultAsync(c => c.UserId == company2User.Id);
            }
            companies.Add(company2);

            // Company 3 - DataTech
            var company3Email = "jobs@datatech.com";
            var company3User = await userManager.FindByEmailAsync(company3Email);
            Company? company3 = null;
            if (company3User == null)
            {
                var corp3 = new ApplicationUser
                {
                    UserName = "datatech",
                    Email = company3Email,
                    EmailConfirmed = true,
                    UserType = "Company",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(corp3, "Company@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(corp3, "Company");

                    company3 = new Company
                    {
                        UserId = corp3.Id,
                        CompanyName = "DataTech Analytics",
                        Industry = "Data Science & Analytics",
                        Description = "Data-driven insights for modern businesses using AI and machine learning.",
                        ContactPerson = "Emily Wong",
                        Email = company3Email,
                        Phone = "+1 (555) 765-4321",
                        Address = "789 Data Drive",
                        City = "Boston",
                        State = "Massachusetts",
                        Country = "United States",
                        ZipCode = "02101",
                        Website = "https://www.datatechanalytics.com",
                        FoundedYear = 2018,
                        CompanySize = "11-50"
                    };
                    context.Companies.Add(company3);
                    await context.SaveChangesAsync();
                }
            }
            else
            {
                company3 = await context.Companies.FirstOrDefaultAsync(c => c.UserId == company3User.Id);
            }
            companies.Add(company3);

            // Create jobs for each company
            var allJobs = new List<Job>();

            // Jobs for Company 1 (TechCorp)
            if (company1 != null)
            {
                var techJobs = new[]
                {
                    new Job
                    {
                        CompanyId = company1.CompanyId,
                        Title = "Senior Full Stack Developer",
                        Description = "Experienced developer to lead enterprise application development.",
                        Requirements = "5+ years experience, C#, ASP.NET Core, React, SQL Server",
                        Location = "San Francisco, CA (Hybrid)",
                        JobType = "Full-Time",
                        Category = "Software Development",
                        SalaryRange = "$100,000 - $140,000",
                        Salary = 120000,
                        Deadline = DateTime.UtcNow.AddMonths(1),
                        Status = "Active",
                        PostedDate = DateTime.UtcNow.AddDays(-10)
                    },
                    new Job
                    {
                        CompanyId = company1.CompanyId,
                        Title = "DevOps Engineer",
                        Description = "Build and maintain infrastructure and deployment pipelines.",
                        Requirements = "3+ years DevOps, Docker, Kubernetes, CI/CD",
                        Location = "Remote",
                        JobType = "Full-Time",
                        Category = "DevOps",
                        SalaryRange = "$90,000 - $130,000",
                        Salary = 110000,
                        Deadline = DateTime.UtcNow.AddMonths(2),
                        Status = "Active",
                        PostedDate = DateTime.UtcNow.AddDays(-5)
                    }
                };

                foreach (var job in techJobs)
                {
                    if (!await context.Jobs.AnyAsync(j => j.Title == job.Title && j.CompanyId == company1.CompanyId))
                    {
                        context.Jobs.Add(job);
                        await context.SaveChangesAsync();
                        allJobs.Add(job);
                    }
                }
            }

            // Jobs for Company 2 (Creative Agency)
            if (company2 != null)
            {
                var marketingJobs = new[]
                {
                    new Job
                    {
                        CompanyId = company2.CompanyId,
                        Title = "Digital Marketing Manager",
                        Description = "Lead digital marketing campaigns for major brands.",
                        Requirements = "4+ years marketing experience, SEO, content strategy, analytics",
                        Location = "New York, NY (Hybrid)",
                        JobType = "Full-Time",
                        Category = "Marketing",
                        SalaryRange = "$70,000 - $100,000",
                        Salary = 85000,
                        Deadline = DateTime.UtcNow.AddMonths(1),
                        Status = "Active",
                        PostedDate = DateTime.UtcNow.AddDays(-8)
                    },
                    new Job
                    {
                        CompanyId = company2.CompanyId,
                        Title = "Content Strategist",
                        Description = "Develop content strategies for diverse client portfolios.",
                        Requirements = "3+ years content marketing, copywriting, editorial experience",
                        Location = "New York, NY (On-site)",
                        JobType = "Full-Time",
                        Category = "Marketing",
                        SalaryRange = "$60,000 - $80,000",
                        Salary = 70000,
                        Deadline = DateTime.UtcNow.AddMonths(1),
                        Status = "Active",
                        PostedDate = DateTime.UtcNow.AddDays(-12)
                    }
                };

                foreach (var job in marketingJobs)
                {
                    if (!await context.Jobs.AnyAsync(j => j.Title == job.Title && j.CompanyId == company2.CompanyId))
                    {
                        context.Jobs.Add(job);
                        await context.SaveChangesAsync();
                        allJobs.Add(job);
                    }
                }
            }

            // Jobs for Company 3 (DataTech)
            if (company3 != null)
            {
                var dataJobs = new[]
                {
                    new Job
                    {
                        CompanyId = company3.CompanyId,
                        Title = "Junior Data Scientist",
                        Description = "Join our team to work on machine learning projects.",
                        Requirements = "MS in Data Science or related field, Python, TensorFlow, SQL",
                        Location = "Boston, MA (On-site)",
                        JobType = "Full-Time",
                        Category = "Data Science",
                        SalaryRange = "$65,000 - $85,000",
                        Salary = 75000,
                        Deadline = DateTime.UtcNow.AddMonths(1),
                        Status = "Active",
                        PostedDate = DateTime.UtcNow.AddDays(-6)
                    },
                    new Job
                    {
                        CompanyId = company3.CompanyId,
                        Title = "Senior Data Analyst",
                        Description = "Analyze complex datasets and provide actionable insights.",
                        Requirements = "5+ years analytics, SQL, Python/R, data visualization tools",
                        Location = "Boston, MA (Hybrid)",
                        JobType = "Full-Time",
                        Category = "Data Science",
                        SalaryRange = "$85,000 - $115,000",
                        Salary = 100000,
                        Deadline = DateTime.UtcNow.AddMonths(2),
                        Status = "Active",
                        PostedDate = DateTime.UtcNow.AddDays(-15)
                    }
                };

                foreach (var job in dataJobs)
                {
                    if (!await context.Jobs.AnyAsync(j => j.Title == job.Title && j.CompanyId == company3.CompanyId))
                    {
                        context.Jobs.Add(job);
                        await context.SaveChangesAsync();
                        allJobs.Add(job);
                    }
                }
            }

            // Create applications (multiple job seekers applying to multiple jobs)
            foreach (var job in allJobs)
            {
                // Each job gets 1-3 random applications
                var applicantCount = new Random().Next(1, 4);
                var shuffledSeekers = jobSeekers.OrderBy(x => Guid.NewGuid()).Take(applicantCount);

                foreach (var seeker in shuffledSeekers)
                {
                    if (seeker.profile != null)
                    {
                        var existingApp = await context.JobApplications
                            .FirstOrDefaultAsync(ja => ja.JobId == job.JobId && ja.JobSeekerId == seeker.profile.JobSeekerId);

                        if (existingApp == null)
                        {
                            var statuses = new[] { "Pending", "Reviewed", "Accepted", "Rejected" };
                            var randomStatus = statuses[new Random().Next(statuses.Length)];

                            var application = new JobApplication
                            {
                                JobId = job.JobId,
                                JobSeekerId = seeker.profile.JobSeekerId,
                                FullName = $"{seeker.firstName} {seeker.lastName}",
                                Email = seeker.email,
                                Phone = seeker.profile.Phone ?? "+1 (555) 000-0000",
                                CoverLetter = $"I am excited to apply for the {job.Title} position. My skills and experience make me a great fit for this role.",
                                ResumePath = "/uploads/resumes/sample-resume.pdf",
                                AppliedDate = DateTime.UtcNow.AddDays(-new Random().Next(1, 20)),
                                Status = randomStatus
                            };
                            context.JobApplications.Add(application);
                        }
                    }
                }
            }

            await context.SaveChangesAsync();
        }
    }
}
