using Microsoft.AspNetCore.Mvc;
using BookingApp.Models.Dtos;
using BookingApp.Models;
using BookingApp.Interfaces;
using BookingApp.Services;

namespace BookingApp.Controllers;

public class ListingController : ControllerBase
{
    private readonly IImageService _imageService;
    private readonly IListingService _listingService;

    public ListingController(IImageService imageService, IListingService listingService)
    {
        _imageService = imageService;
        _listingService = listingService;
    }



    //[HttpGet("{id}")]
    //public IActionResult GetById(int id)
    //{
    //    var listing = _context.Listings.Find(id);
    //    return listing == null ? NotFound() : Ok(listing);
    //}
}