using System;
namespace BookingApp.Models.Dtos;

public class ListingCreateDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public int GuestsCount { get; set; }
    public decimal PricePerNight { get; set; }
    public int RealtorId { get; set; }
}