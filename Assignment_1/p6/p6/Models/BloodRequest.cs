using System;
using System.Collections.Generic;

namespace p6.Models;

public partial class BloodRequest
{
    public int RequestId { get; set; }

    public int UserId { get; set; }

    public int? HospitalId { get; set; }

    public string BloodGroup { get; set; } = null!;

    public int RequiredUnits { get; set; }

    public DateOnly RequiredDate { get; set; }

    public string Urgency { get; set; } = null!;

    public string RequestStatus { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime CreatedDate { get; set; }

    public virtual Hospital? Hospital { get; set; }

    public virtual User User { get; set; } = null!;
}
