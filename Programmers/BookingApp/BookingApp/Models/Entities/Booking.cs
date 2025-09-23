using System.ComponentModel.DataAnnotations.Schema;

namespace BookingApp.Models.Entities
{
    public enum BookingStatus
    {
        Pending,     // очікує підтвердження
        Confirmed,   // підтверджено
        Cancelled,    // скасовано
        Completed
    }
    public class Booking
    {
        public int Id { get; set; }

        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }

        public TimeSpan? EstimatedArrivalTime { get; set; }
        public string? Comment { get; set; }

        public int GuestsCount { get; set; }
        public decimal TotalPrice { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public BookingStatus Status { get; set; } = BookingStatus.Pending;

        public int ListingId { get; set; }
        public Listing Listing { get; set; } = null!;

        public int ClientId { get; set; }
        [ForeignKey(nameof(ClientId))]
        public ApplicationUser Client { get; set; } = null!;

        public string FirstName { get; set; }
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;

        public bool ReceiveConfirmationEmail { get; set; }
        public bool ForAnotherPerson { get; set; }

        public string CardHolderName { get; set; } = string.Empty;
        public string CardNumber { get; set; } = string.Empty;
        public string Expiration { get; set; } = string.Empty;
        public string Cvc { get; set; } = string.Empty;

    }
}
