using System;
using System.Collections.Generic;

namespace demka27.Models;

public partial class Service
{
    public int ServiceId { get; set; }

    public string? ServiceName { get; set; }

    public int? Cost { get; set; }

    public string? Description { get; set; }
}
