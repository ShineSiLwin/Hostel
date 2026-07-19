using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Hostel.Models.Db;
using Hostel.Models.ViewModels;
using Hostel.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hostel.Controllers;

public class AccountController : Controller
{
    private readonly HostelDbContext _context;
    private readonly IPasswordHasher _passwordHasher;

    public AccountController(HostelDbContext context, IPasswordHasher passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (role == "Admin")
                return RedirectToAction("Index", "Admin");
            else
                return RedirectToAction("Index", "Student");
        }
        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string role = model.Role;
        int userId = 0;
        string displayName = string.Empty;
        bool isAuthenticated = false;

        if (role == "Admin")
        {
            var admin = await _context.Admins.FirstOrDefaultAsync(a => a.Username == model.Username);
            if (admin != null && _passwordHasher.VerifyPassword(model.Password, admin.PasswordHash))
            {
                userId = admin.Id;
                displayName = admin.Name;
                isAuthenticated = true;
            }
        }
        else // Student
        {
            var student = await _context.Students.FirstOrDefaultAsync(s => s.Username == model.Username);
            if (student != null && _passwordHasher.VerifyPassword(model.Password, student.PasswordHash))
            {
                userId = student.Id;
                displayName = student.Name;
                isAuthenticated = true;
            }
        }

        if (isAuthenticated)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Name, displayName),
                new Claim(ClaimTypes.Role, role),
                new Claim("Username", model.Username)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            TempData["SuccessMessage"] = $"Welcome back, {displayName}!";
            
            if (role == "Admin")
                return RedirectToAction("Index", "Admin");
            else
                return RedirectToAction("Index", "Student");
        }

        ModelState.AddModelError(string.Empty, "Invalid username or password.");
        return View(model);
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Check unique username across both tables
        bool usernameExists = await _context.Students.AnyAsync(s => s.Username == model.Username) ||
                              await _context.Admins.AnyAsync(a => a.Username == model.Username);

        if (usernameExists)
        {
            ModelState.AddModelError("Username", "Username is already taken.");
            return View(model);
        }

        string hashedPassword = _passwordHasher.HashPassword(model.Password);

        if (model.Role == "Admin")
        {
            var admin = new Admin
            {
                Name = model.Name,
                Username = model.Username,
                PasswordHash = hashedPassword,
                FatherName = model.FatherName,
                Address = model.Address,
                PhoneNo = model.PhoneNo
            };
            _context.Admins.Add(admin);
        }
        else // Student
        {
            var student = new Student
            {
                Name = model.Name,
                Username = model.Username,
                PasswordHash = hashedPassword,
                FatherName = model.FatherName,
                Address = model.Address,
                PhoneNo = model.PhoneNo,
                RollNo = model.RollNo,
                Year = model.Year
            };
            _context.Students.Add(student);
        }

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Registration successful! Please login.";
        return RedirectToAction("Login");
    }

    [HttpGet]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["SuccessMessage"] = "Logged out successfully.";
        return RedirectToAction("Login");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
