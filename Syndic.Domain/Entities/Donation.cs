namespace Syndic.Domain.Entities;

public class Donation
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;

    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string Message { get; set; } = string.Empty;
    
    public string StripeSessionId { get; set; } = string.Empty;
}
