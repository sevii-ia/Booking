using System.ComponentModel.DataAnnotations;

namespace BookingApp.Models.Dtos
{
    public class VerifyUserCodeDto
    {
        public string Email { get; set; }

        [Required(ErrorMessage = "Введіть код")]
        [StringLength(4, MinimumLength = 4, ErrorMessage = "Код має містити 4 символи")]
        public string Code { get; set; }
    }
}
