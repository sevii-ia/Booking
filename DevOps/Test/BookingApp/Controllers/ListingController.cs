using Microsoft.AspNetCore.Mvc;
using BookingApp.Models.Dtos;
using BookingApp.Models;

namespace BookingApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ListingController : ControllerBase
{
    private readonly AppDbContext _context;

    public ListingController(AppDbContext context)
    {
        _context = context;
    }

    //[HttpPost]
    //public IActionResult CreateListing([FromBody] ListingCreateDto dto)
    //{
    //    var listing = new Listing
    //    {
    //        Title = dto.Title,
    //        Description = dto.Description,
    //        Address = dto.Address,
    //        Latitude = dto.Latitude,
    //        Longitude = dto.Longitude,
    //        GuestsCount = dto.GuestsCount,
    //        PricePerDay = dto.PricePerNight,
    //        RealtorId = dto.RealtorId,
    //        CreatedAt = DateTime.UtcNow,
    //        IsActive = true
    //    };

    //    _context.Listings.Add(listing);
    //    _context.SaveChanges();

    //    return CreatedAtAction(nameof(GetById), new { id = listing.Id }, listing);
    //}

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var listing = _context.Listings.Find(id);
        return listing == null ? NotFound() : Ok(listing);
    }
}