using BookingApp.Models.Entities;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace BookingApp.Models.Dtos
{
    public class ListingCreationDto
    {
        [Required(ErrorMessage = "Назва обов'язкова для заповнення")]
        [StringLength(100, ErrorMessage = "Назва не може перевищувати 100 символів")]
        public string Title { get; set; } = string.Empty;
        [Required(ErrorMessage = "Опис обов'язковий для заповнення")]
        [StringLength(1500, ErrorMessage = "Опис не може перевищувати 1500 символів")]
        public string Description { get; set; } = string.Empty;
        [Required(ErrorMessage = "Оберіть місто")]
        public int CityId { get; set; }
        [Required(ErrorMessage = "Адреса обов'язкова")]
        public int AddressId { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }
        [Range(1, 10000, ErrorMessage = "Розмір повинен бути більший за 0")]
        public float Size { get; set; }
        [Range(1, 50, ErrorMessage = "Кількість гостей повинна бути від 1 до 50")]
        public int GuestsCount { get; set; }
        [Range(1, 100000, ErrorMessage = "Ціна за день повинна бути більшою за 0")]
        public decimal PricePerDay { get; set; }//!
        [Required(ErrorMessage = "Оберіть тип розміщення")]

        public int StayTypeId { get; set; }
        [Required(ErrorMessage = "Оберіть тип помешкання")]
        public int PropertyTypeId { get; set; }
        [Required(ErrorMessage = "Оберіть категорію")]
        public int CategoryId { get; set; }

        public bool AllowsChildren { get; set; }
        public bool ProvidesCribs { get; set; }
        public bool AllowsPets { get; set; }
        [Range(0, 20, ErrorMessage = "Кількість ванних кімнат повинна бути від 0 до 20")]
        public int? BathroomsCount { get; set; }
        [Required(ErrorMessage = "Вкажіть час заселення (з)")]
        public TimeSpan CheckInFrom { get; set; }
        [Required(ErrorMessage = "Вкажіть час заселення (до)")]
        public TimeSpan CheckInTo { get; set; }

        [Required(ErrorMessage = "Вкажіть час виселення (з)")]
        public TimeSpan CheckOutFrom { get; set; }

        [Required(ErrorMessage = "Вкажіть час виселення (до)")]
        public TimeSpan CheckOutTo { get; set; }

        public bool AcceptLongBookings { get; set; }

        [Required(ErrorMessage = "Вкажіть доступну дату")]
        public DateTime AvailableFrom { get; set; }

        [MinLength(1, ErrorMessage = "Додайте хоча б одне фото")]
        public List<string> PhotoPaths { get; set; } = new();
        public List<ListingBedroomsDto> Bedrooms { get; set; } = new List<ListingBedroomsDto>();
        public List<int> SelectedAmenitiesIds { get; set; } = new List<int>();
    }
    public class FinalizeListingViewModel
    {
        public int ListingId { get; set; }
    }
    public class StepThirteenViewModel
    {
        [Required(ErrorMessage = "Завантажте хоча б одне фото.")]
        [MinPhotos(6, ErrorMessage = "Треба завантажити мінімум {0} фото.")]
        public List<IFormFile> Photos { get; set; } = new();

        public List<string> PhotoPaths { get; set; } = new();
    }
    public class MinPhotosAttribute : ValidationAttribute
    {
        private readonly int _minCount;
        public MinPhotosAttribute(int minCount) => _minCount = minCount;

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var list = value as List<IFormFile>;
            if (list != null && list.Count < _minCount)
            {
                return new ValidationResult(FormatErrorMessage(_minCount.ToString()));
            }
            return ValidationResult.Success;
        }
    }
    public class StepTwelveViewModel
    {
        [Range(1, 100000, ErrorMessage = "Ціна за день повинна бути більшою за 0")]
        public decimal PricePerDay { get; set; }
    }
    public class StepElevenViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Вкажіть час заселення (з)")]
        public TimeSpan? CheckInFrom { get; set; }

        [Required(ErrorMessage = "Вкажіть час заселення (до)")]
        public TimeSpan? CheckInTo { get; set; }

        [Required(ErrorMessage = "Вкажіть час виселення (з)")]
        public TimeSpan? CheckOutFrom { get; set; }

        [Required(ErrorMessage = "Вкажіть час виселення (до)")]
        public TimeSpan? CheckOutTo { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (CheckInFrom.HasValue && CheckInTo.HasValue && CheckInFrom.Value >= CheckInTo.Value)
            {
                yield return new ValidationResult(
                    "Час заселення 'з' повинен бути менший за 'до'",
                    new[] { nameof(CheckInFrom), nameof(CheckInTo) }
                );
            }

            if (CheckOutFrom.HasValue && CheckOutTo.HasValue && CheckOutFrom.Value >= CheckOutTo.Value)
            {
                yield return new ValidationResult(
                    "Час виселення 'з' повинен бути менший за 'до'",
                    new[] { nameof(CheckOutFrom), nameof(CheckOutTo) }
                );
            }

            //if (CheckInTo.HasValue && CheckOutFrom.HasValue && CheckInTo.Value > CheckOutFrom.Value)
            //{
            //    yield return new ValidationResult(
            //        "Час заселення (до) не може бути пізніше часу виселення (з)",
            //        new[] { nameof(CheckInTo), nameof(CheckOutFrom) }
            //    );
            //}
        }
    }
    public class StepTenViewModel
    {
        [Required(ErrorMessage = "Назва обов'язкова для заповнення")]
        [StringLength(100, ErrorMessage = "Назва не може перевищувати 100 символів")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Опис обов'язковий для заповнення")]
        [StringLength(1500, ErrorMessage = "Опис не може перевищувати 1500 символів")]
        public string Description { get; set; } = string.Empty;

        [Range(1, 10000, ErrorMessage = "Розмір повинен бути більший за 0")]
        public float Size { get; set; }
    }
    public class StepNineViewModel
    {
        public List<int> SelectedAmenitiesIds { get; set; } = new();
        public List<Amenities> Amenities { get; set; } = new();
    }



    public class ListingBedroomsDto
    {
        public string RoomType { get; set; } = string.Empty;
        [Range(1, 20, ErrorMessage = "Кількість спальних місць має бути від 1 до 20")]
        public int BedsCount { get; set; }
    }
    public class StepBedroomsViewModel
    {
        public ListingCreationDto Listing { get; set; } = new ListingCreationDto();

        public string NewRoomType { get; set; } = "Спальня";
        public int NewBedsCount { get; set; } = 1;
    }
 
    public class StepFourViewModel
    {
        public int StayTypeId { get; set; } 
        public List<StayTypes> StayTypes { get; set; } = new();
    }
    public class StepSixViewModel
    {
        public int PropertyTypeId { get; set; }
        public List<PropertyTypes> PropertyTypes { get; set; } = new();
    }
    public class StepSevenViewModel
    {
        [Required(ErrorMessage = "Оберіть категорію")]
        public int CategoryId {  get; set; }
        [ValidateNever]
        public List<ListingCategories> ListingCategories { get; set; }
    }
    public class StepFiveDto
    {
        [Required(ErrorMessage = "Введіть країну")]
        public string Country { get; set; } = string.Empty;
        [Required(ErrorMessage = "Введіть регіон")]
        public string Region { get; set; } = string.Empty;
        [Required(ErrorMessage = "Введіть місто")]
        public string City { get; set; } = string.Empty;
        [Required(ErrorMessage = "Введіть вулицю")]
        public string Street { get; set; } = string.Empty;

        [Required(ErrorMessage = "Поштовий індекс обов'язковий")]
        [RegularExpression(@"^\d{4,10}$", ErrorMessage = "Некоректний поштовий індекс")]
        public string ZipCode { get; set; } = string.Empty;
        public string? ApartmentInfo { get; set; } = string.Empty; 
    }
    
}
