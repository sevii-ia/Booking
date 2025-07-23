namespace BookingApp.Models.Entities
{
    public class City
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public int RegionId { get; set; }
        public Region Region { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public ICollection<CityPhoto> Photos { get; set; } = new List<CityPhoto>();
        public ICollection<Listing> Listings { get; set; } = new List<Listing>();
    }

}
