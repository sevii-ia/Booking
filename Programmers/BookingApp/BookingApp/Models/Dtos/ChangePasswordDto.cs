using System.ComponentModel.DataAnnotations;

namespace BookingApp.Models.Dtos
{
    public class ChangePasswordDto
    {
        [Required(ErrorMessage = "Вкажіть поточний пароль")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вкажіть новий пароль")]
        [MinLength(6, ErrorMessage = "Пароль має містити мінімум 6 символів")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Підтвердіть новий пароль")]
        [Compare("NewPassword", ErrorMessage = "Паролі не співпадають")]
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }
}