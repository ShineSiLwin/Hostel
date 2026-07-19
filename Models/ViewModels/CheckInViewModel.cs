using System.ComponentModel.DataAnnotations;

namespace Hostel.Models.ViewModels;

public class CheckInViewModel
{
    [Required(ErrorMessage = "Latitude is required")]
    public double Latitude { get; set; }

    [Required(ErrorMessage = "Longitude is required")]
    public double Longitude { get; set; }
}
