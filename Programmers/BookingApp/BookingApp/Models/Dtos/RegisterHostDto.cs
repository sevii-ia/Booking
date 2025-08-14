using System.ComponentModel.DataAnnotations;

namespace BookingApp.Models.Dtos
{
    public class RegisterHostDto
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;
        [Required]

        public string UserName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
