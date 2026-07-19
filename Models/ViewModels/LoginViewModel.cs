using System.ComponentModel.DataAnnotations;

namespace Hostel.Models.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Username is required")]
    [StringLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select your role")]
    public string Role { get; set; } = "Student"; // "Student" or "Admin"
}
