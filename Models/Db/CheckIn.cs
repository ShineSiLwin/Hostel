using System;
using System.Collections.Generic;

namespace Hostel.Models.Db;

public partial class CheckIn
{
    public int Id { get; set; }

    public int StudentId { get; set; }

    public TimeOnly CheckInTime { get; set; }

    public DateOnly Date { get; set; }

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public string Status { get; set; } = null!;

    public string? AdminNote { get; set; }

    public virtual Student Student { get; set; } = null!;
}
