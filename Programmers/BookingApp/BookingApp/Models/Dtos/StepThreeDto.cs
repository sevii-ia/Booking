using System.ComponentModel.DataAnnotations;

namespace BookingApp.Models.Dtos
{
    public class StepThreeDto
    {
        [Required]
        public DateTime AvailableFrom { get; set; }

        public bool AcceptLongBookings { get; set; }
    }
}
