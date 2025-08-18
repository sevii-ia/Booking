using BookingApp.Models.ViewModels;
using BookingApp.Models.Entities;
using Microsoft.EntityFrameworkCore;
namespace BookingApp.Services
{
    public class SearchService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<SearchService> _logger;

        public SearchService(AppDbContext context, ILogger<SearchService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<object> GetCitiesAsync(string query)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
                {
                    _logger.LogInformation("GetCitiesAsync: Query is empty or too short, returning empty list.");
                    return new { data = new List<object>() };
                }

                var cities = await _context.Cities
                    .Include(c => c.Region)
                    .ThenInclude(r => r.Country)
                    .Where(c => EF.Functions.Like(c.Name, $"%{query}%"))
                    .Take(5)
                    .Select(c => new
                    {
                        city = c.Name,
                        countryCode = c.Region.Country.Name
                    })
                    .ToListAsync();

                _logger.LogInformation($"GetCitiesAsync: Query='{query}', found {cities.Count} cities");
                foreach (var city in cities)
                {
                    _logger.LogInformation($"City: {city.city}, Country: {city.countryCode}");
                }

                return new { data = cities };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetCitiesAsync");
                return new { data = new List<object>() };
            }
        }

        public async Task<object> SearchAsync(SearchViewModel model)
        {
            try
            {
                _logger.LogInformation($"Search Input: Destination={model?.Destination ?? "null"}, CheckInDate={model?.CheckInDate}, CheckOutDate={model?.CheckOutDate}, AdultsCount={model?.AdultsCount}, AllowsPets={model?.AllowsPets}, Page={model?.Page}, PageSize={model?.PageSize}");

                bool hasValidFilters = !string.IsNullOrWhiteSpace(model?.Destination) ||
                                      (model?.CheckInDate.HasValue == true && model?.CheckOutDate.HasValue == true) ||
                                      model?.AdultsCount > 0 ||
                                      model?.AllowsPets == true;

                if (!hasValidFilters)
                {
                    _logger.LogInformation("No valid search filters provided, returning empty list.");
                    return new
                    {
                        success = true,
                        data = new List<object>(),
                        totalPages = 0,
                        currentPage = model?.Page ?? 1,
                        totalItems = 0
                    };
                }

                string cityName = null;
                string countryName = null;
                if (!string.IsNullOrWhiteSpace(model?.Destination))
                {
                    var destinationParts = model.Destination.Split(',', StringSplitOptions.TrimEntries);
                    cityName = destinationParts.Length > 0 ? destinationParts[0] : null;
                    countryName = destinationParts.Length > 1 ? destinationParts[1] : null;
                }
                _logger.LogInformation($"Parsed Destination: cityName={cityName ?? "null"}, countryName={countryName ?? "null"}");

                var query = _context.Listings
                    .Include(l => l.Address)
                    .ThenInclude(a => a.City)
                    .ThenInclude(c => c.Region)
                    .ThenInclude(r => r.Country)
                    .Include(l => l.Photos)
                    .Where(l => l.IsActive);

                _logger.LogInformation("Building query with IsActive filter");

                if (!string.IsNullOrEmpty(cityName))
                {
                    query = query.Where(l => EF.Functions.Like(l.Address.City.Name, cityName));
                    _logger.LogInformation($"Applied city filter: {cityName}");
                }
                else
                {
                    _logger.LogInformation("No city filter applied");
                }

                if (!string.IsNullOrEmpty(countryName))
                {
                    query = query.Where(l => EF.Functions.Like(l.Address.City.Region.Country.Name, countryName));
                    _logger.LogInformation($"Applied country filter: {countryName}");
                }
                else
                {
                    _logger.LogInformation("No country filter applied");
                }

                if (model?.CheckInDate.HasValue == true && model?.CheckOutDate.HasValue == true)
                {
                    query = query.Where(l => _context.ListingAvailability.Any(la =>
                        la.ListingId == l.Id &&
                        la.AvailableFrom.Date <= model.CheckInDate.Value.Date &&
                        la.AvailableTo.Date >= model.CheckOutDate.Value.Date &&
                        !_context.Bookings.Any(b =>
                            b.ListingId == l.Id &&
                            b.Status != BookingStatus.Pending &&
                            (b.CheckInDate <= model.CheckOutDate.Value.TimeOfDay &&
                             b.CheckOutDate >= model.CheckInDate.Value.TimeOfDay)
                        )
                    ));
                    _logger.LogInformation($"Applied date filter: CheckIn={model.CheckInDate.Value.Date}, CheckOut={model.CheckOutDate.Value.Date}");
                }
                else
                {
                    _logger.LogInformation("No date filter applied");
                }

                if (model?.AdultsCount > 0)
                {
                    query = query.Where(l => l.GuestsCount >= model.AdultsCount);
                    _logger.LogInformation($"Applied adults count filter: {model.AdultsCount}");
                }
                else
                {
                    _logger.LogInformation("No adults count filter applied");
                }

                if (model?.AllowsPets == true)
                {
                    query = query.Where(l => l.AllowsPets == true);
                    _logger.LogInformation("Applied AllowsPets filter: true");
                }
                else
                {
                    _logger.LogInformation("No AllowsPets filter applied");
                }

                var totalItems = await query.CountAsync();
                var totalPages = (int)Math.Ceiling(totalItems / (double)model.PageSize);
                var listings = await query
                    .OrderBy(l => l.PricePerDay)
                    .Skip((model.Page - 1) * model.PageSize)
                    .Take(model.PageSize)
                    .Select(l => new
                    {
                        l.Id,
                        l.Title,
                        l.Description,
                        City = l.Address.City.Name,
                        Country = l.Address.City.Region.Country.Name,
                        l.PricePerDay,
                        PhotoUrl = l.Photos.FirstOrDefault() != null ? l.Photos.FirstOrDefault().Url : "No photo",
                        l.GuestsCount,
                        l.AllowsPets,
                        AvailableFrom = l.AvailableFrom
                    })
                    .ToListAsync();

                _logger.LogInformation($"Total listings after filtering: {listings.Count}");
                foreach (var listing in listings)
                {
                    _logger.LogInformation($"Post-filter: ID={listing.Id}, City={listing.City}, Country={listing.Country}, AllowsPets={listing.AllowsPets}, GuestsCount={listing.GuestsCount}, AvailableFrom={listing.AvailableFrom}");
                }

                return new
                {
                    success = true,
                    data = listings,
                    totalPages,
                    currentPage = model.Page,
                    totalItems
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during search");
                return new { success = false, message = "An error occurred during search" };
            }
        }
        public async Task<List<ListingCardViewModel>> GetTopRatedListingsAsync(int count = 6)
        {
            try
            {
                // Підтягнемо фото та відгуки для підрахунку середнього рейтингу
                var q = _context.Listings
                    .Where(l => l.IsActive)
                    .Include(l => l.Photos)
                    .Include(l => l.Address.City)
                        .ThenInclude(c => c.Region)
                        .ThenInclude(r => r.Country)
                    .Include(l => l.Reviews);

                var items = await q
                    .Select(l => new
                    {
                        l.Id,
                        l.Title,
                        l.PricePerDay,
                        City = l.Address.City.Name,
                        Country = l.Address.City.Region.Country.Name,
                        PhotoUrl = l.Photos.OrderBy(p => p.Id).Select(p => p.Url).FirstOrDefault(),
                        AvgRating = l.Reviews.Any() ? l.Reviews.Average(r => (double)r.Rating) : 0.0
                    })
                    .OrderByDescending(x => x.AvgRating)
                    .ThenByDescending(x => x.Id)
                    .Take(count)
                    .ToListAsync();

                var result = items.Select(x => new ListingCardViewModel
                {
                    Id = x.Id,
                    Title = x.Title,
                    PricePerDay = x.PricePerDay,
                    City = x.City,
                    Country = x.Country,
                    PhotoUrl = string.IsNullOrWhiteSpace(x.PhotoUrl) ? "/images/placeholder.jpg" : (x.PhotoUrl.StartsWith("/") ? x.PhotoUrl : "/" + x.PhotoUrl),
                    AverageRating = Math.Round(x.AvgRating, 2)
                }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetTopRatedListingsAsync failed");
                return new List<ListingCardViewModel>();
            }
        }
    }
}