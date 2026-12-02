namespace BookingApp.Models.Entities
{
    public class Address
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public float Latitude { get; set; } 
        public float Longitude { get; set; }
        public string Street { get; set; } = string.Empty ;
        public string ZipCode { get; set; } = string.Empty;
        public string? ApartmentInfo {  get; set; } = string.Empty; // Floor, unit number, etc.

        public int CityId { get; set; }
        public City City { get; set; }

    }
}
