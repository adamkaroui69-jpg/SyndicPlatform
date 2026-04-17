namespace Syndic.Domain.Entities;

public class NewsItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public DateTime PublishedDate { get; set; }

    public ICollection<NewsLike> Likes { get; set; } = new List<NewsLike>();
}
