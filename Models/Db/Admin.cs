using System;
using System.Collections.Generic;

namespace Hostel.Models.Db;

public partial class Admin
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? FatherName { get; set; }

    public string? Address { get; set; }

    public string? PhoneNo { get; set; }
}
