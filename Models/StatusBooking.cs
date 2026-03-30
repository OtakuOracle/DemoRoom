using System;
using System.Collections.Generic;

namespace demka27.Models;

public partial class StatusBooking
{
    public int StatusBookingId { get; set; }

    public string? StatusBookingName { get; set; }

    public virtual ICollection<Booking> BookingServices { get; set; } = new List<Booking>();

    public virtual ICollection<Booking> BookingStatusBookings { get; set; } = new List<Booking>();
}
