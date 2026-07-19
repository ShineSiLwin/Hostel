using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Hostel.Models.Db;
using Hostel.Models.ViewModels;
using Hostel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hostel.Controllers;

[Authorize(Roles = "Student")]
public class StudentController : Controller
{
    private readonly HostelDbContext _context;
    private readonly IGeolocationService _geolocationService;
    private readonly IPasswordHasher _passwordHasher;

    public StudentController(HostelDbContext context, IGeolocationService geolocationService, IPasswordHasher passwordHasher)
    {
        _context = context;
        _geolocationService = geolocationService;
        _passwordHasher = passwordHasher;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        int studentId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);

        // Check if student has already checked in today
        var todayCheckIn = await _context.CheckIns
            .FirstOrDefaultAsync(c => c.StudentId == studentId && c.Date == today);

        ViewBag.TodayCheckIn = todayCheckIn;
        
        // Pass current geofence settings for information/display if needed
        var settings = await _context.SystemSettings.FirstOrDefaultAsync();
        ViewBag.Radius = settings?.RadiusMeters ?? 300.0;

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CheckIn([FromBody] CheckInViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return Json(new { success = false, message = "Invalid coordinates provided." });
        }

        int studentId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);

        // Check double check-in
        var existingCheckIn = await _context.CheckIns
            .AnyAsync(c => c.StudentId == studentId && c.Date == today);

        if (existingCheckIn)
        {
            return Json(new { success = false, message = "You have already checked in today." });
        }

        // Get system settings
        var settings = await _context.SystemSettings.FirstOrDefaultAsync();
        if (settings == null)
        {
            return Json(new { success = false, message = "System location settings are not configured by admin." });
        }

        // Calculate distance
        double distance = _geolocationService.CalculateDistance(
            model.Latitude, model.Longitude,
            settings.TargetLatitude, settings.TargetLongitude
        );

        if (distance > settings.RadiusMeters)
        {
            return Json(new { 
                success = false, 
                message = $"Check-in failed. You are outside the allowed radius (Distance: {distance:F1}m, Allowed: {settings.RadiusMeters:F1}m)." 
            });
        }

        // Create CheckIn record
        var checkIn = new CheckIn
        {
            StudentId = studentId,
            CheckInTime = TimeOnly.FromDateTime(DateTime.Now),
            Date = today,
            Latitude = model.Latitude,
            Longitude = model.Longitude,
            Status = "Pending"
        };

        _context.CheckIns.Add(checkIn);
        await _context.SaveChangesAsync();

        return Json(new { 
            success = true, 
            message = $"Success! Your check-in is pending admin approval (Distance: {distance:F1}m)." 
        });
    }

    [HttpGet]
    public async Task<IActionResult> History()
    {
        int studentId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var checkIns = await _context.CheckIns
            .Where(c => c.StudentId == studentId)
            .OrderByDescending(c => c.Date)
            .ThenByDescending(c => c.CheckInTime)
            .ToListAsync();

        return View(checkIns);
    }

    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        int studentId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var student = await _context.Students.FindAsync(studentId);
        if (student == null)
        {
            return NotFound();
        }

        var model = new StudentProfileViewModel
        {
            Name = student.Name,
            FatherName = student.FatherName,
            Address = student.Address,
            PhoneNo = student.PhoneNo,
            RollNo = student.RollNo,
            Year = student.Year
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(StudentProfileViewModel model)
    {
        int studentId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var student = await _context.Students.FindAsync(studentId);
        if (student == null)
        {
            return NotFound();
        }

        // Check if other fields are valid
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Handle password change if requested
        if (!string.IsNullOrEmpty(model.NewPassword))
        {
            if (string.IsNullOrEmpty(model.CurrentPassword))
            {
                ModelState.AddModelError("CurrentPassword", "Current password is required to set a new password.");
                return View(model);
            }

            if (!_passwordHasher.VerifyPassword(model.CurrentPassword, student.PasswordHash))
            {
                ModelState.AddModelError("CurrentPassword", "Current password is incorrect.");
                return View(model);
            }

            student.PasswordHash = _passwordHasher.HashPassword(model.NewPassword);
        }

        // Update other info
        student.Name = model.Name;
        student.FatherName = model.FatherName;
        student.Address = model.Address;
        student.PhoneNo = model.PhoneNo;
        student.RollNo = model.RollNo;
        student.Year = model.Year;

        _context.Students.Update(student);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Profile updated successfully.";
        return RedirectToAction("Profile");
    }
}
