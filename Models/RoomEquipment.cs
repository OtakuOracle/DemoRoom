using System;
using System.Collections.Generic;

namespace demka27.Models;

public partial class RoomEquipment
{
    public int RoomEquipmentId { get; set; }

    public int? RoomId { get; set; }

    public int? EquipmentId { get; set; }

    public virtual Equipment? Equipment { get; set; }

    public virtual Room? Room { get; set; }
}
