using System;
using System.Collections.Generic;

namespace Hostel.Models.Db;

public partial class Student
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? FatherName { get; set; }

    public string? Address { get; set; }

    public string? PhoneNo { get; set; }

    public string? RollNo { get; set; }

    public string? Year { get; set; }

    public DateOnly RegistrationDate { get; set; }

    public virtual ICollection<CheckIn> CheckIns { get; set; } = new List<CheckIn>();
}
