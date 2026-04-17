namespace Syndic.Domain.Entities;

public class VotingCampaign
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Vote> Votes { get; set; } = new List<Vote>();
}

public class Vote
{
    public int Id { get; set; }
    public int CampaignId { get; set; }
    public VotingCampaign Campaign { get; set; } = null!;

    public int ResidentId { get; set; }
    public ApplicationUser Resident { get; set; } = null!;

    public string Choice { get; set; } = string.Empty; // e.g., "Yes", "No", "Option A"
}
