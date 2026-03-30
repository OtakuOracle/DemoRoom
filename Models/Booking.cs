using System;
using System.Collections.Generic;

namespace demka27.Models;

public partial class Booking
{
    public int BookingId { get; set; }

    public int? UserId { get; set; }

    public int? RoomId { get; set; }

    public DateOnly? DateStart { get; set; }

    public TimeOnly? TimeStart { get; set; }

    public int? Duration { get; set; }

    public int? StatusBookingId { get; set; }

    public int? ServiceId { get; set; }

    public DateOnly? DataCreate { get; set; }

    public virtual Room? Room { get; set; }

    public virtual StatusBooking? Service { get; set; }

    public virtual StatusBooking? StatusBooking { get; set; }

    public virtual User? User { get; set; }
}
