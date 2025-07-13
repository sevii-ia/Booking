using System.ComponentModel.DataAnnotations;

namespace BookingApp.Models.Dtos
{
    public class PasswordResetRequestDto
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
