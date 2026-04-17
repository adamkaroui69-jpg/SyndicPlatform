namespace Syndic.Shared.DTOs;

public class CheckoutSessionRequest
{
    public decimal ResidenceFeeAmount { get; set; }
    public string Month { get; set; } = string.Empty;
    
    // Optional
    public decimal? DonationAmount { get; set; }
    public string? DonationMessage { get; set; }
    
    public string SuccessUrl { get; set; } = string.Empty;
    public string CancelUrl { get; set; } = string.Empty;
}
