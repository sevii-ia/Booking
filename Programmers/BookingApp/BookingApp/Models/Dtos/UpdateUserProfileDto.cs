using System.ComponentModel.DataAnnotations;

namespace BookingApp.Models.Dtos
{
    public class UpdateUserProfileDto
    {
        [Required(ErrorMessage = "Вкажіть ім'я")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вкажіть прізвище")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вкажіть дату народження")]
        [DataType(DataType.Date)]
        public DateTime Birthday { get; set; }

        [Required(ErrorMessage = "Вкажіть email")]
        [EmailAddress(ErrorMessage = "Некоректний email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вкажіть юзернейм")]
        public string UserName { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Некоректний номер телефону")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вкажіть громадянство")]
        public string Citizenship { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вкажіть стать")]
        [RegularExpression("Male|Female|Other", ErrorMessage = "Некоректне значення статі")]
        public string Sex { get; set; } = string.Empty;


        [Required(ErrorMessage = "Вкажіть тип власника")]
        public string OwnerType { get; set; } = string.Empty;

        public string? UserPhotoUrl { get; set; }
    }
}