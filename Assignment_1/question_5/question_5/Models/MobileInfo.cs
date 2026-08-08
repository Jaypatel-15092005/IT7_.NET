using System;
using System.Collections.Generic;

namespace question_5.Models;

public partial class MobileInfo
{
    public int MobileId { get; set; }

    public string MobileName { get; set; } = null!;

    public decimal Price { get; set; }

    public int Ram { get; set; }

    public int ManufacturerId { get; set; }

    public virtual Manufacturer Manufacturer { get; set; } = null!;
}
