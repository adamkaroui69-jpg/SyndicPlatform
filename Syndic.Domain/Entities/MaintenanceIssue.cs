namespace Syndic.Domain.Entities;

public class MaintenanceIssue
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, In Progress, Resolved
    public DateTime ReportedAt { get; set; } = DateTime.UtcNow;

    public int ReportedById { get; set; }
    public ApplicationUser ReportedBy { get; set; } = null!;
}
