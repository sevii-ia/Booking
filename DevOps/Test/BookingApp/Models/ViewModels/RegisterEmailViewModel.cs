using System.ComponentModel.DataAnnotations;

namespace BookingApp.Models.ViewModels
{
    public class RegisterEmailViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
