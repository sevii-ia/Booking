using System.ComponentModel.DataAnnotations;

namespace BookingApp.Models.Dtos
{
    public class RegisterHostDto
    {
        [Required(ErrorMessage = "Ім'я є обов'язковим")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Логін є обов'язковим")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Електронна пошта є обов'язковою")]
        [EmailAddress(ErrorMessage = "Введіть правильну електронну адресу")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Пароль є обов'язковим")]
        [MinLength(6, ErrorMessage = "Пароль має містити щонайменше 6 символів")]
        public string Password { get; set; } = string.Empty;
    }
}
