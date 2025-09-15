namespace BookingApp.Models.ViewModels
{
    public class BlockUserViewModel
    {
        public int UserId { get; set; }

        public DateTime? LockoutEnd { get; set; }
    }

}
