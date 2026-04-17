namespace Syndic.Domain.Entities;

public class Apartment
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Block { get; set; } = string.Empty;
    public int Floor { get; set; }
    
    public int? OwnerId { get; set; }
    public ApplicationUser? Owner { get; set; }
}
