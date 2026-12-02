namespace BookingApp.Models.Dtos
{
    public class BookingDto
    {
        public int Id { get; set; }
        public int ListingId { get; set; }
        public string ListingTitle { get; set; }
        public string Location { get; set; } // Location, for example "City, Region, Country".
        public DateTime CheckInTime { get; set; }
        public DateTime CheckOutTime { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; }
        public int ClientId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string PhotoUrl { get; set; } // Photo URL.
        // Host fields.
        public string ClientFirstName { get; set; }
        public string ClientLastName { get; set; }
        public string ClientEmail { get; set; }
        public string ClientPhoneNumber { get; set; }
    }
}
