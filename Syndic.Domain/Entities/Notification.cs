namespace Syndic.Domain.Entities;

public class Notification
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // e.g., "PaymentReminder", "MaintenanceAlert"
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
    
    public int? UserId { get; set; } // If null, broadcasts to everyone
    public ApplicationUser? User { get; set; }
}
