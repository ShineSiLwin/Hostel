using System;
using System.Collections.Generic;

namespace Hostel.Models.ViewModels;

public class AdminDashboardViewModel
{
    public DateOnly SelectedDate { get; set; }
    public List<CheckInDetailViewModel> CheckIns { get; set; } = new();
    public int TotalPending { get; set; }
    public int TotalAccepted { get; set; }
    public int TotalRejected { get; set; }
}

public class CheckInDetailViewModel
{
    public int CheckInId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string RollNo { get; set; } = string.Empty;
    public string Year { get; set; } = string.Empty;
    public TimeOnly CheckInTime { get; set; }
    public DateOnly Date { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double DistanceFromTargetMeters { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, Accepted, Rejected
    public string? AdminNote { get; set; }
}
