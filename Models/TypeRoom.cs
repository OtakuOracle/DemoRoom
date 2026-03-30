using System;
using System.Collections.Generic;

namespace demka27.Models;

public partial class TypeRoom
{
    public int TypeRoomId { get; set; }

    public string? TypeRoomName { get; set; }

    public virtual ICollection<Room> Rooms { get; set; } = new List<Room>();
}
