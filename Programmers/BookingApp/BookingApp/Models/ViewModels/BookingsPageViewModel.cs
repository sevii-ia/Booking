using BookingApp.Models.Dtos;
using BookingApp.Models.Entities;

namespace BookingApp.Models.ViewModels
{
    public class BookingsPageViewModel
    {
        public ApplicationUser User { get; set; }
        public IEnumerable<BookingDto> Bookings { get; set; }
    }

}
