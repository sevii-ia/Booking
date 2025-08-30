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
            _http.DefaultRequestHeaders.UserAgent.ParseAdd("BookingApp/1.0 (+http://localhost)");
        }

        public async Task<(double lat, double lon)?> GetCityCoordinatesAsync(string city, string country)
        {
            var url = $"https://nominatim.openstreetmap.org/search?city={Uri.EscapeDataString(city)}&country={Uri.EscapeDataString(country)}&format=json&limit=1";
            return await FetchCoordinatesAsync(url);
        }

        public async Task<(double lat, double lon)?> GetAddressCoordinatesAsync(string street, string city, string country, string? zipCode = null)
        {
            var url = $"https://nominatim.openstreetmap.org/search?street={Uri.EscapeDataString(street)}&city={Uri.EscapeDataString(city)}&country={Uri.EscapeDataString(country)}";

            if (!string.IsNullOrEmpty(zipCode))
                url += $"&postalcode={Uri.EscapeDataString(zipCode)}";

            url += "&format=json&limit=1";

            return await FetchCoordinatesAsync(url);
        }

        private async Task<(double lat, double lon)?> FetchCoordinatesAsync(string url)
        {
            var response = await _http.GetStringAsync(url);
            var results = JsonSerializer.Deserialize<List<NominatimResult>>(response);

            if (results != null && results.Count > 0)
            {
                return (results[0].Latitude, results[0].Longitude);
            }


            return null;
        }

        private class NominatimResult
        {
            [JsonPropertyName("lat")]
            public string Lat { get; set; } = "";

            [JsonPropertyName("lon")]
            public string Lon { get; set; } = "";

            [JsonIgnore]
            public double Latitude =>
                double.TryParse(Lat, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var val) ? val : 0;

            [JsonIgnore]
            public double Longitude =>
                double.TryParse(Lon, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var val) ? val : 0;
        }
    }
}
