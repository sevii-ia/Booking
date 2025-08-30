namespace BookingApp.Models.Dtos;

public class UserAdminViewDto
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime Birthday { get; set; }
    public string Citizenship { get; set; } = string.Empty;
    public string Sex { get; set; } = string.Empty;
    public string? OwnerType { get; set; }
    public bool IsBlocked { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? UserPhotoUrl { get; set; }
    public List<string> Roles { get; set; } = new();
}