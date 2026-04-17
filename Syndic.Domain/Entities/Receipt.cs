namespace Syndic.Domain.Entities;

public class Receipt
{
    public int Id { get; set; }
    public string ReceiptNumber { get; set; } = string.Empty;
    public DateTime IssuedDate { get; set; }
    public decimal Amount { get; set; }
    
    // Can link to a Payment or Donation
    public int? PaymentId { get; set; }
    public Payment? Payment { get; set; }
    
    public int? DonationId { get; set; }
    public Donation? Donation { get; set; }
}
