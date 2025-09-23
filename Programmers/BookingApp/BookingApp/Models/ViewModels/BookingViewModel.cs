using System.ComponentModel.DataAnnotations;

namespace BookingApp.Models.ViewModels
{

  
    public class BookingStep1ViewModel
    {
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int GuestsCount { get; set; }

        public int ListingId { get; set; }

        public decimal TotalPrice { get; set; }

        public string? Comment { get; set; }
        public TimeSpan? EstimatedArrivalTime { get; set; }
    }
    public class BookingStep2ViewModel
    {
        [Required(ErrorMessage = "Ім’я обов’язкове")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Використовуйте латинські символи")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Прізвище обов’язкове")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Використовуйте латинські символи")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email обов’язковий")]
        [EmailAddress(ErrorMessage = "Некоректний email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Номер телефону обов’язковий")]
        [Phone(ErrorMessage = "Некоректний номер телефону")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вкажіть країну")]
        public string Country { get; set; } = string.Empty;

        public bool ReceiveConfirmationEmail { get; set; }
        public bool ForAnotherPerson { get; set; }

        public int ListingId { get; set; }
        public decimal TotalPrice { get; set; }

    
        public string? Comment { get; set; }
        public TimeSpan? EstimatedArrivalTime { get; set; }
    }
    public class BookingStep3ViewModel
    {
        [Required(ErrorMessage = "Вкажіть ім’я на карті")]
        public string CardHolderName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вкажіть номер картки")]
        [RegularExpression(@"^\d{16}$", ErrorMessage = "Номер картки має містити 16 цифр")]
        public string CardNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вкажіть термін дії")]
        [RegularExpression(@"^(0[1-9]|1[0-2])\/([0-9]{2})$", ErrorMessage = "Формат MM/YY")]
        public string Expiration { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вкажіть CVC")]
        [RegularExpression(@"^\d{3,4}$", ErrorMessage = "CVC має містити 3-4 цифри")]
        public string Cvc { get; set; } = string.Empty;

        public bool ReceiveConfirmationEmail { get; set; }
        public bool ForAnotherPerson { get; set; }

        public int ListingId { get; set; }
        public decimal TotalPrice { get; set; }

  
        public string? Comment { get; set; }
        public TimeSpan? EstimatedArrivalTime { get; set; }
    }

  
    public class BookingViewModel
        {
        public DateTime CheckInDate { get; set; } = DateTime.Today.AddDays(1);
        public DateTime CheckOutDate { get; set; } = DateTime.Today.AddDays(2);
        public int GuestsCount { get; set; } = 1;

        public TimeSpan? EstimatedArrivalTime { get; set; }
        public string? Comment { get; set; }

        public string FirstName { get; set; } = string.Empty;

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

        public int ListingId { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public class BookingPageViewModel
    {
        public BookingViewModel Booking { get; set; }
        public ListingBookingViewModel Listing { get; set; }
    }
    public class ListingBookingViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string PropertyType { get; set; } = string.Empty;

        public string Street { get; set; } = string.Empty;    
        public string City { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;

        public TimeSpan CheckInFrom { get; set; }
        public TimeSpan CheckInTo { get; set; }
        public TimeSpan CheckOutFrom { get; set; }
        public TimeSpan CheckOutTo { get; set; }

        public decimal PricePerDay { get; set; }
        public int GuestsCount { get; set; }

        public int ReviewsCount { get; set; }
        public double Rating { get; set; } 
        public string RatingText { get; set; } = "-";

        public List<string> PhotosUrls { get; set; } = new List<string>();

        //public DateTime AvailableFrom { get; set; }
    }

}
