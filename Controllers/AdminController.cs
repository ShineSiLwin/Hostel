using System;
using System.Linq;
using System.Threading.Tasks;
using Hostel.Models.Db;
using Hostel.Models.ViewModels;
using Hostel.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hostel.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly HostelDbContext _context;
    private readonly IGeolocationService _geolocationService;

    public AdminController(HostelDbContext context, IGeolocationService geolocationService)
    {
        _context = context;
        _geolocationService = geolocationService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? date)
    {
        DateOnly filterDate;
        if (string.IsNullOrEmpty(date) || !DateOnly.TryParse(date, out filterDate))
        {
            filterDate = DateOnly.FromDateTime(DateTime.Today);
        }

        var settings = await _context.SystemSettings.FirstOrDefaultAsync() 
                       ?? new SystemSetting { TargetLatitude = 16.8661, TargetLongitude = 96.1951, RadiusMeters = 300.0 };

        var checkIns = await _context.CheckIns
            .Include(c => c.Student)
            .Where(c => c.Date == filterDate)
            .ToListAsync();

        var checkInDetails = checkIns.Select(c => new CheckInDetailViewModel
        {
            CheckInId = c.Id,
            StudentName = c.Student.Name,
            Username = c.Student.Username,
            RollNo = c.Student.RollNo ?? "-",
            Year = c.Student.Year ?? "-",
            CheckInTime = c.CheckInTime,
            Date = c.Date,
            Latitude = c.Latitude,
            Longitude = c.Longitude,
            Status = c.Status,
            AdminNote = c.AdminNote,
            DistanceFromTargetMeters = _geolocationService.CalculateDistance(
                c.Latitude, c.Longitude,
                settings.TargetLatitude, settings.TargetLongitude
            )
        }).ToList();

        var model = new AdminDashboardViewModel
        {
            SelectedDate = filterDate,
            CheckIns = checkInDetails,
            TotalPending = checkInDetails.Count(c => c.Status == "Pending"),
            TotalAccepted = checkInDetails.Count(c => c.Status == "Accepted"),
            TotalRejected = checkInDetails.Count(c => c.Status == "Rejected")
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id, string? adminNote, string? date)
    {
        var checkIn = await _context.CheckIns.FindAsync(id);
        if (checkIn == null)
        {
            return NotFound();
        }

        checkIn.Status = "Accepted";
        checkIn.AdminNote = adminNote;

        _context.CheckIns.Update(checkIn);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Check-in request approved.";
        return RedirectToAction("Index", new { date });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string? adminNote, string? date)
    {
        var checkIn = await _context.CheckIns.FindAsync(id);
        if (checkIn == null)
        {
            return NotFound();
        }

        checkIn.Status = "Rejected";
        checkIn.AdminNote = adminNote;

        _context.CheckIns.Update(checkIn);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Check-in request rejected.";
        return RedirectToAction("Index", new { date });
    }

    [HttpGet]
    public async Task<IActionResult> Students(string? search, string? year, string? date)
    {
        var query = _context.Students.AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(s => s.Name.Contains(search) 
                                  || s.Username.Contains(search) 
                                  || s.RollNo.Contains(search));
        }

        if (!string.IsNullOrEmpty(year))
        {
            query = query.Where(s => s.Year == year);
        }

        if (!string.IsNullOrEmpty(date) && DateOnly.TryParse(date, out var parsedDate))
        {
            query = query.Where(s => s.RegistrationDate == parsedDate);
        }

        var students = await query
            .OrderByDescending(s => s.Id) // Latest registered student at the top
            .ToListAsync();

        ViewBag.Search = search;
        ViewBag.Year = year;
        ViewBag.Date = date;

        return View(students);
    }

    [HttpGet]
    public async Task<IActionResult> Settings()
    {
        var settings = await _context.SystemSettings.FirstOrDefaultAsync();
        
        var model = new AdminSettingsViewModel
        {
            TargetLatitude = settings?.TargetLatitude ?? 16.8661,
            TargetLongitude = settings?.TargetLongitude ?? 96.1951,
            RadiusMeters = settings?.RadiusMeters ?? 300.0
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Settings(AdminSettingsViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var settings = await _context.SystemSettings.FirstOrDefaultAsync();

        if (settings == null)
        {
            settings = new SystemSetting
            {
                TargetLatitude = model.TargetLatitude,
                TargetLongitude = model.TargetLongitude,
                RadiusMeters = model.RadiusMeters
            };
            _context.SystemSettings.Add(settings);
        }
        else
        {
            settings.TargetLatitude = model.TargetLatitude;
            settings.TargetLongitude = model.TargetLongitude;
            settings.RadiusMeters = model.RadiusMeters;
            _context.SystemSettings.Update(settings);
        }

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Geofence settings updated successfully.";
        return RedirectToAction("Settings");
    }
}
