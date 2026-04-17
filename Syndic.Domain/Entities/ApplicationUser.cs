namespace Syndic.Domain.Entities;

public class ApplicationUser
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public byte[] PasswordSalt { get; set; } = Array.Empty<byte>();
    
    public string Block { get; set; } = string.Empty;
    public string ApartmentNumber { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Role { get; set; } = "Resident"; // Default role

    public string? RefreshToken { get; set; }
    public DateTime RefreshTokenExpiryTime { get; set; }
    public string? FcmToken { get; set; }

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public ICollection<Donation> Donations { get; set; } = new List<Donation>();
    public ICollection<Apartment> Apartments { get; set; } = new List<Apartment>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
