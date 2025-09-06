using System;

namespace BookingApp.Models.ViewModels
{
    public class ConfirmationViewModel
    {
        public int BookingId { get; set; }
        public string ListingTitle { get; set; } = null!;
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int Nights => (int)Math.Ceiling((CheckOutDate - CheckInDate).TotalDays);

        public decimal Total { get; set; }

        // Guest info
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }

        // Optional card/payment info
        public string? CardLast4 { get; set; }
        public string? PaymentMethod { get; set; }
    }
}
