using System.ComponentModel.DataAnnotations;

namespace Hostel.Models.ViewModels;

public class AdminSettingsViewModel
{
    [Required(ErrorMessage = "Target Latitude is required")]
    [Range(-90.0, 90.0, ErrorMessage = "Latitude must be between -90 and 90")]
    [Display(Name = "Target Latitude")]
    public double TargetLatitude { get; set; }

    [Required(ErrorMessage = "Target Longitude is required")]
    [Range(-180.0, 180.0, ErrorMessage = "Longitude must be between -180 and 180")]
    [Display(Name = "Target Longitude")]
    public double TargetLongitude { get; set; }

    [Required(ErrorMessage = "Proximity Radius is required")]
    [Range(1.0, 100000.0, ErrorMessage = "Radius must be between 1 and 100,000 meters")]
    [Display(Name = "Proximity Radius (meters)")]
    public double RadiusMeters { get; set; } = 300.0;
}
