namespace BookingApp.Models.Entities
{
    public class PropertyTypes // House, apartment, hotel, or other.
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ICollection<Listing> Listings { get; set; } = new List<Listing>();

    }
}
