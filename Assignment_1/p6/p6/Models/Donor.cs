using System;
using System.Collections.Generic;

namespace p6.Models;

public partial class Donor
{
    public int DonorId { get; set; }

    public int UserId { get; set; }

    public string BloodGroup { get; set; } = null!;

    public DateOnly? DateOfBirth { get; set; }

    public DateOnly? LastDonationDate { get; set; }

    public bool IsAvailable { get; set; }

    public virtual User User { get; set; } = null!;
}
