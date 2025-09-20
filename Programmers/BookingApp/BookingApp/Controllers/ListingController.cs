using BookingApp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class ListingController : ControllerBase
{
    private readonly AppDbContext _context;

    public ListingController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/listing?page=1&pageSize=20
    [HttpGet]
    public async Task<IActionResult> GetAll(int page = 1, int pageSize = 20)
    {
        var query = _context.Listings
            .Include(l => l.Address)
                .ThenInclude(a => a.City)
            .Include(l => l.Photos)
            .Include(l => l.Reviews);

        var totalItems = await query.CountAsync();

        var listings = await query
            .OrderBy(l => l.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(l => new
            {
                l.Id,
                l.Title,
                l.Description,
                l.PricePerDay,
                City = l.Address.City.Name,
                Photos = l.Photos.Select(p => p.Url).ToList(),
                Rating = l.Reviews.Select(r => (double?)r.Rating).DefaultIfEmpty(0).Average()
            })
            .ToListAsync();

        return Ok(new
        {
            success = true,
            data = listings,
            totalItems,
            currentPage = page,
            totalPages = (int)Math.Ceiling(totalItems / (double)pageSize)
        });
    }

    // GET: api/listing/top
    [HttpGet("top")]
    public async Task<IActionResult> GetTopRated(int count = 5)
    {
        var listings = await _context.Listings
            .Include(l => l.Address)
                .ThenInclude(a => a.City)
            .Include(l => l.Photos)
            .Include(l => l.Reviews)
            .OrderByDescending(l => l.Reviews.Select(r => (double?)r.Rating).DefaultIfEmpty(0).Average())
            .Take(count)
            .Select(l => new
            {
                l.Id,
                l.Title,
                l.Description,
                l.PricePerDay,
                City = l.Address.City.Name,
                Photos = l.Photos.Select(p => p.Url).ToList(),
                Rating = l.Reviews.Select(r => (double?)r.Rating).DefaultIfEmpty(0).Average()
            })
            .ToListAsync();

        return Ok(new { success = true, data = listings });
    }
}