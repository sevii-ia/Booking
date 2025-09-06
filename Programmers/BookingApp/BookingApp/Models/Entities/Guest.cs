using BookingApp.Models.Entities;

public class Guest
{
    public int Id { get; set; }

    public int BookingId { get; set; }
    public Booking Booking { get; set; } = null!;

    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;

    public bool IsForMyself { get; set; }
    public bool IsBusinessTrip { get; set; }
    public string? BedPreference { get; set; }
    public string? SpecialRequests { get; set; }
    public string? ArrivalTime { get; set; }
}
