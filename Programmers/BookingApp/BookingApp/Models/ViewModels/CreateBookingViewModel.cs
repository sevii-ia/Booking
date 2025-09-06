using BookingApp.Models.Entities;

namespace BookingApp.Models.ViewModels
{
    public class CreateBookingViewModel
    {
        public Booking Booking { get; set; }
        public Listing Listing { get; set; }
        public int ListingId { get; set; }


        public int Nights => (int)Math.Ceiling((Booking.CheckOutDate - Booking.CheckInDate).TotalDays);
    }

}
