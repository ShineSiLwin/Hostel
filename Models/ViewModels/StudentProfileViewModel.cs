using System.ComponentModel.DataAnnotations;

namespace Hostel.Models.ViewModels;

public class StudentProfileViewModel
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Father's Name")]
    [StringLength(100)]
    public string? FatherName { get; set; }

    [StringLength(255)]
    public string? Address { get; set; }

    [Display(Name = "Phone Number")]
    [StringLength(20)]
    public string? PhoneNo { get; set; }

    [Display(Name = "Roll Number")]
    [StringLength(50)]
    public string? RollNo { get; set; }

    [StringLength(50)]
    public string? Year { get; set; }

    [DataType(DataType.Password)]
    [Display(Name = "Current Password (required to change password)")]
    public string? CurrentPassword { get; set; }

    [DataType(DataType.Password)]
    [Display(Name = "New Password")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "New password must be at least 6 characters")]
    public string? NewPassword { get; set; }

    [DataType(DataType.Password)]
    [Display(Name = "Confirm New Password")]
    [Compare("NewPassword", ErrorMessage = "New passwords do not match")]
    public string? ConfirmNewPassword { get; set; }
}
