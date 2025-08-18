using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookingApp.Models.Entities;

namespace BookingApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ListingController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ListingController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/listing
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var listings = await _context.Listings
                .Include(l => l.Photos) // правильна властивість
                .Include(l => l.Reviews)
                .Select(l => new
                {
                    l.Id,
                    l.Title,
                    l.Description,
                    l.PricePerDay,
                    City = l.Address.City.Name,
                    Photos = l.Photos.Select(p => p.Url).ToList(),
                    Rating = l.Reviews.Any() ? l.Reviews.Average(r => r.Rating) : 0
                })
                .ToListAsync();

            return Ok(listings);
        }

        // GET: api/listing/top
        [HttpGet("top")]
        public async Task<IActionResult> GetTopRated()
        {
            var listings = await _context.Listings
                .Include(l => l.Photos)
                .Include(l => l.Reviews)
                .OrderByDescending(l => l.Reviews.Any() ? l.Reviews.Average(r => r.Rating) : 0)
                .Take(5)
                .Select(l => new
                {
                    l.Id,
                    l.Title,
                    l.Description,
                    l.PricePerDay,
                    City = l.Address.City.Name,
                    Photos = l.Photos.Select(p => p.Url).ToList(),
                    Rating = l.Reviews.Any() ? l.Reviews.Average(r => r.Rating) : 0
                })
                .ToListAsync();

            return Ok(listings);
        }
    }
}
