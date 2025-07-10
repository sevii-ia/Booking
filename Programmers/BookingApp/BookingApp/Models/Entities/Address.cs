namespace BookingApp.Models.Entities
{
    public class Address
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Latitude { get; set; } = string.Empty;
        public string Longitude { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty ;
        public string ZipCode { get; set; } = string.Empty;

        public int CityId { get; set; }
        public City City { get; set; }

    }
}
