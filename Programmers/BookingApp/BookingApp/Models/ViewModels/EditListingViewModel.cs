using BookingApp.Models.Entities;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace BookingApp.Models.ViewModels
{
    public class EditListingViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public decimal PricePerDay { get; set; }
        public int GuestsCount { get; set; }
        public float Size { get; set; }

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

        public List<StayTypes> StayTypes { get; set; } = new();
        public List<PropertyTypes> PropertyTypes { get; set; } = new();
        public List<ListingCategories> Categories { get; set; } = new();

        //[BindNever] 
        //public ApplicationUser CurrentUser { get; set; }

    }
}
