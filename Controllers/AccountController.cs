using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using CaughtOnJob.Data;
using CaughtOnJob.Models;
using Microsoft.AspNetCore.Http;

namespace CaughtOnJob.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        public async Task<IActionResult> Login()
        {
            // Redirect authenticated users to their dashboard
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    if (await _userManager.IsInRoleAsync(user, "JobSeeker"))
                    {
                        return RedirectToAction("JobSeekerDashboard", "Dashboard");
                    }
                    if (await _userManager.IsInRoleAsync(user, "Company"))
                    {
                        return RedirectToAction("CompanyDashboard", "Dashboard");
                    }
                    if (await _userManager.IsInRoleAsync(user, "Admin"))
                    {
                        return RedirectToAction("Dashboard", "Admin");
                    }
                }
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Email and password are required";
                return View();
            }

            // Try to find the user by email first
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                ViewBag.Error = "Invalid email or password";
                return View();
            }

            // Sign in the user
            var result = await _signInManager.PasswordSignInAsync(user, password, isPersistent: false, lockoutOnFailure: false);
            if (!result.Succeeded)
            {
                ViewBag.Error = "Invalid email or password";
                return View();
            }

            // Set session values
            HttpContext.Session.SetString("UserId", user.Id);
            HttpContext.Session.SetString("Email", user.Email ?? string.Empty);
            HttpContext.Session.SetString("UserType", user.UserType ?? string.Empty);

            // Redirect by role
            if (await _userManager.IsInRoleAsync(user, "JobSeeker"))
            {
                return RedirectToAction("JobSeekerDashboard", "Dashboard");
            }
            if (await _userManager.IsInRoleAsync(user, "Company"))
            {
                return RedirectToAction("CompanyDashboard", "Dashboard");
            }
            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return RedirectToAction("Dashboard", "Admin");
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Register()
        {
            // Redirect authenticated users to their dashboard
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    if (await _userManager.IsInRoleAsync(user, "JobSeeker"))
                    {
                        return RedirectToAction("JobSeekerDashboard", "Dashboard");
                    }
                    if (await _userManager.IsInRoleAsync(user, "Company"))
                    {
                        return RedirectToAction("CompanyDashboard", "Dashboard");
                    }
                    if (await _userManager.IsInRoleAsync(user, "Admin"))
                    {
                        return RedirectToAction("Dashboard", "Admin");
                    }
                }
            }

            return View();
        }

       [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Register(string username, string email, string password, string confirmPassword, string userType)
{
    if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
    {
        ViewBag.Error = "All fields are required";
        return View();
    }

    if (password != confirmPassword)
    {
        ViewBag.Error = "Passwords do not match";
        return View();
    }

    if (password.Length < 6)
    {
        ViewBag.Error = "Password must be at least 6 characters";
        return View();
    }

    var existingEmail = await _userManager.FindByEmailAsync(email);
    if (existingEmail != null)
    {
        ViewBag.Error = "Email already registered";
        return View();
    }

    var existingUsername = await _userManager.FindByNameAsync(username);
    if (existingUsername != null)
    {
        ViewBag.Error = "Username already taken";
        return View();
    }

    var user = new ApplicationUser
    {
        UserName = username,
        Email = email,
        UserType = userType,
        CreatedAt = DateTime.UtcNow,
        EmailConfirmed = false,
        IsActive = true
    };

    var createResult = await _userManager.CreateAsync(user, password);
    if (!createResult.Succeeded)
    {
        ViewBag.Error = string.Join(" / ", createResult.Errors.Select(e => e.Description));
        return View();
    }

    await _userManager.AddToRoleAsync(user, userType);
    await _signInManager.SignInAsync(user, isPersistent: false);

    HttpContext.Session.SetString("UserId", user.Id);
    HttpContext.Session.SetString("Email", user.Email ?? string.Empty);
    HttpContext.Session.SetString("UserType", user.UserType ?? string.Empty);

    if (userType == "JobSeeker")
    {
        var jobSeeker = new JobSeeker
        {
            UserId = user.Id,
            FirstName = "",
            LastName = "",
            Phone = "",
            Address = ""
        };
        _context.JobSeekers.Add(jobSeeker);
        await _context.SaveChangesAsync();
        return RedirectToAction("CreateProfile", "JobSeeker");
    }
    else if (userType == "Company")
    {
        var company = new Company
        {
            UserId = user.Id,
            CompanyName = "",
            ContactPerson = "",
            Email = email,
            Phone = ""
        };
        _context.Companies.Add(company);
        await _context.SaveChangesAsync();
        return RedirectToAction("CreateProfile", "Company");
    }

    return RedirectToAction(nameof(HomeController.Authenticated), "Home");
}


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterApi([FromForm] string username, [FromForm] string email, [FromForm] string password, [FromForm] string confirmPassword, [FromForm] string userType)
        {
            // Validation
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                return Json(new { success = false, message = "All fields are required" });
            }

            if (password != confirmPassword)
            {
                return Json(new { success = false, message = "Passwords do not match" });
            }

            if (password.Length < 6)
            {
                return Json(new { success = false, message = "Password must be at least 6 characters" });
            }

            var existingEmail = await _userManager.FindByEmailAsync(email);
            if (existingEmail != null)
            {
                return Json(new { success = false, message = "Email already registered" });
            }

            var existingUsername = await _userManager.FindByNameAsync(username);
            if (existingUsername != null)
            {
                return Json(new { success = false, message = "Username already taken" });
            }

            var user = new ApplicationUser
            {
                UserName = username,
                Email = email,
                UserType = userType,
                CreatedAt = DateTime.UtcNow,
                EmailConfirmed = false,
                IsActive = true
            };

            var createResult = await _userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
            {
                return Json(new { success = false, message = string.Join(" / ", createResult.Errors.Select(e => e.Description)) });
            }

            await _userManager.AddToRoleAsync(user, userType);
            await _signInManager.SignInAsync(user, isPersistent: false);

            // Set session values
            HttpContext.Session.SetString("UserId", user.Id);
            HttpContext.Session.SetString("Email", user.Email ?? string.Empty);
            HttpContext.Session.SetString("UserType", user.UserType ?? string.Empty);

            // Create profile entries
            if (userType == "JobSeeker")
            {
                var jobSeeker = new JobSeeker
                {
                    UserId = user.Id,
                    FirstName = "",
                    LastName = "",
                    Phone = "",
                    Address = ""
                };
                _context.JobSeekers.Add(jobSeeker);
                await _context.SaveChangesAsync();
                return Json(new { success = true, redirectUrl = Url.Action("CreateProfile", "JobSeeker") });
            }
            else if (userType == "Company")
            {
                var company = new Company
                {
                    UserId = user.Id,
                    CompanyName = "",
                    ContactPerson = "",
                    Email = email,
                    Phone = ""
                };
                _context.Companies.Add(company);
                await _context.SaveChangesAsync();
                return Json(new { success = true, redirectUrl = Url.Action("CreateProfile", "Company") });
            }

            return Json(new { success = true, redirectUrl = Url.Action(nameof(HomeController.Authenticated), "Home") });
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}