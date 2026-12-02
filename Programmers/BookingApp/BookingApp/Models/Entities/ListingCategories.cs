namespace BookingApp.Models.Entities
{
    public class ListingCategories // Villa, chalet, park, or other.
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
