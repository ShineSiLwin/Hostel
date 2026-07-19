using System;
using System.Collections.Generic;

namespace Hostel.Models.Db;

public partial class SystemSetting
{
    public int Id { get; set; }

    public double TargetLatitude { get; set; }

    public double TargetLongitude { get; set; }

    public double RadiusMeters { get; set; }
}
