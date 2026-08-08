using System;
using System.Collections.Generic;

namespace question_5.Models;

public partial class Manufacturer
{
    public int ManufacturerId { get; set; }

    public string? ManufacturerName { get; set; }

    public virtual ICollection<MobileInfo> MobileInfos { get; set; } = new List<MobileInfo>();
}
