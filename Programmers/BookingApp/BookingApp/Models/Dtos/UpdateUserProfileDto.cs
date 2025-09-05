using System.ComponentModel.DataAnnotations;

namespace BookingApp.Models.Dtos
{
    public class UpdateUserProfileDto
    {
        [Display(Name = "Ім’я")]
        [Required(ErrorMessage = "Вкажіть ім'я")]
        public string FirstName { get; set; } = string.Empty;

        [Display(Name = "Прізвище")]
        [Required(ErrorMessage = "Вкажіть прізвище")]
        public string LastName { get; set; } = string.Empty;

        [Display(Name = "Дата народження")]
        [Required(ErrorMessage = "Вкажіть дату народження")]
        [DataType(DataType.Date)]
        public DateTime? Birthday { get; set; }

        [Display(Name = "Електронна пошта")]
        [Required(ErrorMessage = "Вкажіть email")]
        [EmailAddress(ErrorMessage = "Некоректний email")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Ім’я користувача")]
        [Required(ErrorMessage = "Вкажіть юзернейм")]
        public string UserName { get; set; } = string.Empty;

        [Display(Name = "Номер телефону")]
        [Required(ErrorMessage = "Вкажіть номер телефону")]
        [Phone(ErrorMessage = "Некоректний номер телефону")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Display(Name = "Громадянство")]
        public string? Citizenship { get; set; }

        [Display(Name = "Стать")]
        public string? Sex { get; set; }

        [Display(Name = "Тип власника")]
        public string? OwnerType { get; set; }

        public string? UserPhotoUrl { get; set; }
    }
}