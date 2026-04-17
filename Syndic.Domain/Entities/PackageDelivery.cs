namespace Syndic.Domain.Entities;

public class PackageDelivery
{
    public int Id { get; set; }
    public string CourierName { get; set; } = string.Empty;
    public string PackageDetails { get; set; } = string.Empty;
    public DateTime ArrivedAt { get; set; } = DateTime.UtcNow;
    public bool IsPickedUp { get; set; }

    public int ResidentId { get; set; }
    public ApplicationUser Resident { get; set; } = null!;
}
