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
                _logger.LogInformation(
                    $"Search Input: Destination={model?.Destination ?? "null"}, " +
                    $"CheckInDate={model?.CheckInDate}, CheckOutDate={model?.CheckOutDate}, " +
                    $"AdultsCount={model?.AdultsCount}, AllowsPets={model?.AllowsPets}, " +
                    $"Page={model?.Page}, PageSize={model?.PageSize}");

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

                string? cityName = null;
                string? countryName = null;
                if (!string.IsNullOrWhiteSpace(model?.Destination))
                {
                    var parts = model.Destination.Split(',', StringSplitOptions.TrimEntries);
                    cityName = parts.Length > 0 ? parts[0] : null;
                    countryName = parts.Length > 1 ? parts[1] : null;
                }

                var query = _context.Listings
                    .Include(l => l.Address)
                        .ThenInclude(a => a.City)
                            .ThenInclude(c => c.Region)
                                .ThenInclude(r => r.Country)
                    .Include(l => l.Photos)
                    .Include(l => l.Reviews)
                    .Where(l => l.IsActive)
                    .AsQueryable();

                if (!string.IsNullOrEmpty(cityName))
                {
                    query = query.Where(l => l.Address.City.Name == cityName);
                }

                if (!string.IsNullOrEmpty(countryName))
                {
                    query = query.Where(l => l.Address.City.Region.Country.Name == countryName);
                }

                if (model?.CheckInDate.HasValue == true && model?.CheckOutDate.HasValue == true)
                {
                    var checkIn = model.CheckInDate.Value.Date;
                    var checkOut = model.CheckOutDate.Value.Date;

                    query = query.Where(l => _context.ListingAvailability.Any(la =>
                        la.ListingId == l.Id &&
                        la.AvailableFrom.Date <= checkIn &&
                        la.AvailableTo.Date >= checkOut &&
                        !_context.Bookings.Any(b =>
                            b.ListingId == l.Id &&
                            b.Status != BookingStatus.Pending &&
                            (b.CheckInDate <= checkOut &&
                             b.CheckOutDate >= checkIn)
                        )
                    ));

                    _logger.LogInformation($"Applied date filter: CheckIn={checkIn}, CheckOut={checkOut}");
                }
                else
                {
                    _logger.LogInformation("No date filter applied");
                }

                if (model?.AdultsCount > 0)
                {
                    query = query.Where(l => l.GuestsCount >= model.AdultsCount);
                }
                if (model?.AllowsPets == true)
                {
                    query = query.Where(l => l.AllowsPets == true);
                }

                var totalItems = await query.CountAsync();
                var totalPages = (int)Math.Ceiling(totalItems / (double)(model?.PageSize ?? 10));
                var currentPage = model?.Page ?? 1;
                var listings = await query
                    .OrderBy(l => l.PricePerDay)
                    .Skip((currentPage - 1) * (model?.PageSize ?? 10))
                    .Take(model?.PageSize ?? 10)
                    .Select(l => new ListingCardViewModel
                    {
                        Id = l.Id,
                        Title = l.Title,
                        PricePerDay = l.PricePerDay,
                        City = l.Address.City.Name,
                        Country = l.Address.City.Region.Country.Name,
                        PhotoUrl = l.Photos.Select(p => p.Url).FirstOrDefault() ?? "/images/placeholder.jpg",
                        AverageRating = l.Reviews.Any() ? Math.Round(l.Reviews.Average(r => (double)r.Rating), 2) : 0,
                        ReviewCount = l.Reviews.Count,
                        RatingLabel = l.Reviews.Any()
                            ? (l.Reviews.Average(r => r.Rating) >= 9 ? "Чудово"
                              : l.Reviews.Average(r => r.Rating) >= 8 ? "Дуже добре"
                              : "Добре")
                            : "Без відгуків",
                        IsFavorite = false
                    })
                    .ToListAsync();

                return new
                {
                    success = true,
                    data = listings,
                    totalPages,
                    currentPage,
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
                var items = await _context.Listings
                    .Where(l => l.IsActive)
                    .Include(l => l.Photos)
                    .Include(l => l.Address)
                        .ThenInclude(a => a.City)
                            .ThenInclude(c => c.Region)
                                .ThenInclude(r => r.Country)
                    .Include(l => l.Reviews)
                    .Select(l => new
                    {
                        l.Id,
                        l.Title,
                        l.PricePerDay,
                        City = l.Address.City.Name,
                        Country = l.Address.City.Region.Country.Name,
                        PhotoUrl = l.Photos.OrderBy(p => p.Id).Select(p => p.Url).FirstOrDefault(),
                        AvgRating = l.Reviews.Any() ? l.Reviews.Average(r => (double)r.Rating) : 0.0,
                        ReviewCount = l.Reviews.Count
                    })
                    .OrderByDescending(x => x.AvgRating)
                    .ThenByDescending(x => x.ReviewCount)
                    .ThenByDescending(x => x.Id)
                    .Take(count)
                    .ToListAsync();

                return items.Select(x => new ListingCardViewModel
                {
                    Id = x.Id,
                    Title = x.Title,
                    PricePerDay = x.PricePerDay,
                    City = x.City,
                    Country = x.Country,
                    PhotoUrl = string.IsNullOrWhiteSpace(x.PhotoUrl)
                        ? "/images/placeholder.jpg"
                        : (x.PhotoUrl.StartsWith("/") ? x.PhotoUrl : "/" + x.PhotoUrl),
                    AverageRating = Math.Round(x.AvgRating, 2),
                    ReviewCount = x.ReviewCount,
                    RatingLabel = x.AvgRating >= 9 ? "Чудово"
                                : x.AvgRating >= 8 ? "Дуже добре"
                                : "Добре",
                    IsFavorite = false
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetTopRatedListingsAsync failed");
                return new List<ListingCardViewModel>();
            }
        }
    }
}