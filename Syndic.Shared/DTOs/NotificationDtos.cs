namespace Syndic.Shared.DTOs;

public class SendNotificationRequest
{
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    
    // Target constraints
    public bool ToAllResidents { get; set; }
    public string? TargetBlock { get; set; }
    public string? TargetApartmentNumber { get; set; }
}
