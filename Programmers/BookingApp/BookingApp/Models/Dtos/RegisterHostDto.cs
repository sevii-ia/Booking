using System.ComponentModel.DataAnnotations;

namespace BookingApp.Models.Dtos;

public class RegisterHostDto
{



    [Required(ErrorMessage = "Введіть ім'я користувача")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Ім'я користувача повинно містити від 3 до 50 символів")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть email")]
    [EmailAddress(ErrorMessage = "Невірний формат email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введіть пароль")]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Пароль повинен містити від 6 до 100 символів")]
    public string Password { get; set; } = string.Empty;


}


