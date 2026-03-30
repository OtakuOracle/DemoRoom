using Avalonia.Media.Imaging;
using System;
using System.Collections.Generic;

namespace demka27.Models;

public partial class Room
{
    public int RoomId { get; set; }

    public string? RoomName { get; set; }

    public int? TypeRoomId { get; set; }

    public int? Сapacity { get; set; }

    public int? Cost { get; set; }

    public int? MinTime { get; set; }

    public int? Discount { get; set; }

    public string ColorDiscount
    {
        get
        {
            if (Discount > 20)
            {
                return "#20B2AA";
            }
            else
            {
                return "";
            }
        }
    }

    public string? Description { get; set; }

    public decimal? Rating { get; set; }

    public string? Photo { get; set; }

    public Bitmap GetPhoto
    {
        get
        {
            if (Photo != null && Photo != "")
            {
                return new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "/" + Photo);
            }
            else
            {
                return new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "/images/not.png");
            }
        }
    }

    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    public virtual ICollection<RoomEquipment> RoomEquipments { get; set; } = new List<RoomEquipment>();

    public virtual TypeRoom? TypeRoom { get; set; }
}
