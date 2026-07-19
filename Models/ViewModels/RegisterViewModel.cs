using System.ComponentModel.DataAnnotations;

namespace Hostel.Models.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Role is required")]
    public string Role { get; set; } = "Student"; // "Student" or "Admin"

    [Required(ErrorMessage = "Name is required")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Username is required")]
    [StringLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirm password is required")]
    [Compare("Password", ErrorMessage = "Passwords do not match")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirm Password")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Display(Name = "Father's Name")]
    [StringLength(100)]
    public string? FatherName { get; set; }

    [StringLength(255)]
    public string? Address { get; set; }

    [Display(Name = "Phone Number")]
    [StringLength(20)]
    public string? PhoneNo { get; set; }

    // Student specific fields
    [Display(Name = "Roll Number")]
    [StringLength(50)]
    public string? RollNo { get; set; }

    [StringLength(50)]
    public string? Year { get; set; }
}
