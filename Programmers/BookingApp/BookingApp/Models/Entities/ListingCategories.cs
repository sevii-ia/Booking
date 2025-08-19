namespace BookingApp.Models.Entities
{
    public class ListingCategories//вілла, шале, парк, інше
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
