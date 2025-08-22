using BookingApp.Interfaces;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BookingApp.Services
{
    public class GeocodingService : IGeocodingService
    {
        private readonly HttpClient _http;

        public GeocodingService(HttpClient http)
        {
            _http = http;
        }

        public async Task<(double lat, double lon)?> GetCoordinatesAsync(string fullAddress)
        {
            var url = $"https://nominatim.openstreetmap.org/search?q={Uri.EscapeDataString(fullAddress)}&format=json&limit=1";

            var response = await _http.GetStringAsync(url);
            var results = JsonSerializer.Deserialize<List<NominatimResult>>(response);

            if (results != null && results.Count > 0)
            {
                return (results[0].Lat, results[0].Lon);
            }

            return null;
        }

        private class NominatimResult
        {
            public double Lat { get; set; }
            public double Lon { get; set; }
        }
    }
}
