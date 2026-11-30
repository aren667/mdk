using ClasssroomBooking.Models;
using System.Collections.Generic;
using System.Linq;

namespace ClasssroomBooking.Services
{
    public class BookingService
    {
        private readonly List<Booking> bookings = new List<Booking>();

        public bool AddBooking(Booking booking)
        {
            bool conflict = booking.Any(x =>
                x.RoomId == booking.RoomId &&
                x.Date.Date == booking.Date.Date &&
                x.StartTime < booking.EndTime &&
                booking.StartTime < x.EndTime);

            if (conflict)
                return false;

            booking.Id = booking.Count + 1;
            bookings.Add(booking);
            return true;
        }

        public List<Booking> GetBookings()
        {
            return bookings;
        }
    }
}