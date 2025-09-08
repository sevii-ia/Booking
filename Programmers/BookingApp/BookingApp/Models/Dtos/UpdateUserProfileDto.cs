using System.ComponentModel.DataAnnotations;

namespace BookingApp.Models.Dtos
{
    public class UpdateUserProfileDto
    {
        [Display(Name = "Ім’я")]
        public string FirstName { get; set; } = string.Empty;

        [Display(Name = "Прізвище")]
        public string LastName { get; set; } = string.Empty;

        [Display(Name = "Дата народження")]
        [DataType(DataType.Date)]
        public DateTime? Birthday { get; set; } = DateTime.Now;

        [Display(Name = "Електронна пошта")]
        [Required(ErrorMessage = "Вкажіть email")]
        [EmailAddress(ErrorMessage = "Некоректний email")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Ім’я користувача")]
        [Required(ErrorMessage = "Вкажіть юзернейм")]
        public string UserName { get; set; } = string.Empty;

        [Display(Name = "Номер телефону")]
        [Phone(ErrorMessage = "Некоректний номер телефону")]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Громадянство")]
        public string? Citizenship { get; set; }

        [Display(Name = "Стать")]
        public string? Sex { get; set; }

        [Display(Name = "Тип власника")]
        public string? OwnerType { get; set; }

        public string? UserPhotoUrl { get; set; }
    }
}