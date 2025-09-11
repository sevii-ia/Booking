using BookingApp.Models.Entities;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace BookingApp.Models.ViewModels
{
    public class EditListingViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Назва обов'язкова")]
        [StringLength(100, ErrorMessage = "Назва повинна бути не більше 100 символів")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Опис обов'язковий")]
        [StringLength(1000, ErrorMessage = "Опис повинен бути не більше 1000 символів")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ціна за день обов'язкова")]
        [Range(1, 100000, ErrorMessage = "Ціна має бути від 1 до 100000")]
        public decimal PricePerDay { get; set; }

        [Required(ErrorMessage = "Кількість гостей обов'язкова")]
        [Range(1, 50, ErrorMessage = "Гостей має бути від 1 до 50")]
        public int GuestsCount { get; set; }

        [Required(ErrorMessage = "Розмір обов'язковий")]
        [Range(1, 10000, ErrorMessage = "Розмір повинен бути від 1 до 10000 м²")]
        public float Size { get; set; }

        [Required(ErrorMessage = "Тип проживання обов'язковий")]
        public int StayTypeId { get; set; }

        [Required(ErrorMessage = "Тип власності обов'язковий")]
        public int PropertyTypeId { get; set; }

        [Required(ErrorMessage = "Категорія обов'язкова")]
        public int CategoryId { get; set; }

        public bool AllowsChildren { get; set; }
        public bool ProvidesCribs { get; set; }
        public bool AllowsPets { get; set; }

        [Range(0, 20, ErrorMessage = "Кількість ванних кімнат має бути від 0 до 20")]
        public int? BathroomsCount { get; set; }

        [Required(ErrorMessage = "Час заїзду з обов'язковий")]
        public TimeSpan CheckInFrom { get; set; }

        [Required(ErrorMessage = "Час заїзду до обов'язковий")]
        public TimeSpan CheckInTo { get; set; }

        [Required(ErrorMessage = "Час виїзду з обов'язковий")]
        public TimeSpan CheckOutFrom { get; set; }

        [Required(ErrorMessage = "Час виїзду до обов'язковий")]
        public TimeSpan CheckOutTo { get; set; }

        [Required(ErrorMessage = "Необхідно обрати тип проживання")]
        public List<StayTypes> StayTypes { get; set; } = new();

        [Required(ErrorMessage = "Необхідно обрати тип власності")]
        public List<PropertyTypes> PropertyTypes { get; set; } = new();

        [Required(ErrorMessage = "Необхідно обрати категорію")]
        public List<ListingCategories> Categories { get; set; } = new();

    }
}
