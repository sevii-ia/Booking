namespace BookingApp.Interfaces
{
    public interface IGeocodingService
    {
        Task<(double lat, double lon)?> GetCityCoordinatesAsync(string city, string country);
        Task<(double lat, double lon)?> GetAddressCoordinatesAsync(string street, string city, string country, string? zipCode = null);
    }
}
