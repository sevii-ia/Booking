namespace BookingApp.Models.Dtos
{
    public class BookingDto
    {
        public int Id { get; set; }
        public int ListingId { get; set; }
        public string ListingTitle { get; set; }
        public string Location { get; set; } // Розташування (наприклад, "Місто, Регіон, Країна")
        public DateTime CheckInTime { get; set; }
        public DateTime CheckOutTime { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; }
        public int ClientId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string PhotoUrl { get; set; } // URL фотографії
        // Поля для "Хоста"
        public string ClientFirstName { get; set; }
        public string ClientLastName { get; set; }
        public string ClientEmail { get; set; }
        public string ClientPhoneNumber { get; set; }
    }
}