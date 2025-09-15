using System.ComponentModel.DataAnnotations;

namespace BookingApp.Models.ViewModels
{
    public class BookingStep1ViewModel
    {
        public int ListingId { get; set; }

        [Required(ErrorMessage = "Оберіть дату заїзду")]
        public DateTime CheckInDate { get; set; }

        [Required(ErrorMessage = "Оберіть дату виїзду")]
        public DateTime CheckOutDate { get; set; }

        [Range(1, 20, ErrorMessage = "Кількість гостей має бути від 1 до 20")]
        public int GuestsCount { get; set; }

        public decimal PricePerDay { get; set; }
        public int MaxGuests { get; set; }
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
    }

}
