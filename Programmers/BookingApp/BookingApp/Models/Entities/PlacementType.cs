namespace BookingApp.Models.Entities
{
    public class PlacementType
    {
        public int Id { get; set; }
        public string Name { get; set; } 

        public ICollection<Listing> Listings { get; set; } = new List<Listing>();
    }
}
