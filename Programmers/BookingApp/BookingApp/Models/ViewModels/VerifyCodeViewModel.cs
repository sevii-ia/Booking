using System.ComponentModel.DataAnnotations;

namespace BookingApp.Models.ViewModels
{
    public class VerifyCodeViewModel
    {
        public string Email { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;

    }
}
