using System.ComponentModel.DataAnnotations;

namespace BookingApp.Models.Entities
{
    public class EmailConfirmationCode
    {
        public int Id { get; set; }

        public string Email { get; set; }

        public string Code { get; set; }

        public DateTime ExpiresAt { get; set; }

        public bool IsUsed { get; set; } = false;
    }
}
