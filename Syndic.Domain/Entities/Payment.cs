namespace Syndic.Domain.Entities;

public class Payment
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;

    public decimal Amount { get; set; }
    public string Month { get; set; } = string.Empty; // e.g., "05/2026"
    public DateTime PaymentDate { get; set; }
    public string PaymentMethod { get; set; } = string.Empty; // e.g., "Cash", "Card", "Stripe"
    public string Status { get; set; } = string.Empty; // e.g., "Pending", "Completed"
    
    public string StripeSessionId { get; set; } = string.Empty;
}
