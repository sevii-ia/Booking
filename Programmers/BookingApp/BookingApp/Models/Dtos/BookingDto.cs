using System;

namespace BookingApp.Models.Dtos
{
    public class BookingDto
    {
        public int Id { get; set; }
        public int ListingId { get; set; }
        public string ListingTitle { get; set; } = string.Empty;
        public TimeSpan CheckInTime { get; set; }
        public TimeSpan CheckOutTime { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = string.Empty;
        public int ClientId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}