using System.ComponentModel.DataAnnotations;

namespace BookingApp.Models.Dtos
{
    public class StepThreeDto
    {
        public string DateOption { get; set; }
        [Required]
        public DateTime? AvailableFrom { get; set; }

        public bool AcceptLongBookings { get; set; }
    }
}
