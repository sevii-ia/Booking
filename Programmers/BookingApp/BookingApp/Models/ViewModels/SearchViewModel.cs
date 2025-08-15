namespace BookingApp.Models.ViewModels
{
    public class SearchViewModel
    {
        public string Destination { get; set; } // Наприклад, "Kyiv, UA"
        public DateTime? CheckInDate { get; set; }
        public DateTime? CheckOutDate { get; set; }
        public int AdultsCount { get; set; }
        public bool IncludeFlights { get; set; }
        public bool AllowsPets { get; set; }
        public int Page { get; set; } = 1; // Номер сторінки
        public int PageSize { get; set; } = 10; // Кількість записів на сторінці
    }
}