namespace BookingApp.Interfaces
{
    public interface IGeocodingService
    {
        Task<(double lat, double lon)?> GetCoordinatesAsync(string fullAddress);
    }
}
