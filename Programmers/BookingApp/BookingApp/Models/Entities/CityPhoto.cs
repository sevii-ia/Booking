namespace BookingApp.Models.Entities
{
    public class CityPhoto
    {
        public int Id { get; set; }

        public int CityId { get; set; }
        public City City { get; set; }

        public string Url { get; set; }
    }

}
