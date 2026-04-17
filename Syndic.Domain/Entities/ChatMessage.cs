namespace Syndic.Domain.Entities;

public class ChatMessage
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public int SenderId { get; set; }
    public ApplicationUser Sender { get; set; } = null!;
}
