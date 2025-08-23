using BookingApp.Models.Entities;

namespace BookingApp.Models.Dtos
{
    public class ListingCreationDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int CityId { get; set; }
        public int AddressId { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public float Size { get; set; }
        public int GuestsCount { get; set; }
        public decimal PricePerDay { get; set; }

        public int StayTypeId { get; set; }
        public int PropertyTypeId { get; set; }
        public int CategoryId { get; set; }

        public bool AllowsChildren { get; set; }
        public bool ProvidesCribs { get; set; }
        public bool AllowsPets { get; set; }
        public int? BathroomsCount { get; set; }

        public TimeSpan CheckInFrom { get; set; }
        public TimeSpan CheckInTo { get; set; }
        public TimeSpan CheckOutFrom { get; set; }
        public TimeSpan CheckOutTo { get; set; }

        public bool AcceptLongBookings { get; set; }
        public DateTime AvailableFrom { get; set; }

        public List<string> PhotoPaths { get; set; } = new();
    }
    public class StepFourViewModel
    {
        public int StayTypeId { get; set; } 
        public List<StayTypes> StayTypes { get; set; } = new();
    }
    public class StepFiveDto
    {
        public string Country { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;
        public string? ApartmentInfo { get; set; } = string.Empty; 
    }

}
