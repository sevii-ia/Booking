using System.ComponentModel.DataAnnotations;

namespace BookingApp.Models.ViewModels
{
    public class GuestDetailsViewModel
    {
        public int BookingId { get; set; }
        public int ListingId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int Nights => (int)Math.Ceiling((CheckOutDate - CheckInDate).TotalDays);

        public decimal PricePerNight { get; set; }
        public decimal BasePrice { get; set; }
        public decimal Discount { get; set; }
        public decimal Total { get; set; }

        [Required]
        [Display(Name = "Ім'я")]
        public string FirstName { get; set; } = null!;

        [Required]
        [Display(Name = "Прізвище")]
        public string LastName { get; set; } = null!;

        [Required]
        [EmailAddress]
        [Display(Name = "Електронна пошта")]
        public string Email { get; set; } = null!;

        [Required]
        [Phone]
        [Display(Name = "Телефон")]
        public string PhoneNumber { get; set; } = null!;

        [Display(Name = "Особливі побажання")]
        public string? SpecialRequests { get; set; }

        [Display(Name = "Час прибуття")]
        public string? ArrivalTime { get; set; }
    }

}
