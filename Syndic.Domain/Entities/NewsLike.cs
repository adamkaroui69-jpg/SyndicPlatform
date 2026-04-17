namespace Syndic.Domain.Entities;

public class NewsLike
{
    public int Id { get; set; }
    
    public int NewsItemId { get; set; }
    public NewsItem NewsItem { get; set; } = null!;
    
    public int UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;
}
