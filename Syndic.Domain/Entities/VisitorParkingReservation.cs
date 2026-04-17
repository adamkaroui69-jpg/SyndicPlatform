namespace Syndic.Domain.Entities;

public class VisitorParkingReservation
{
    public int Id { get; set; }
    public string VisitorName { get; set; } = string.Empty;
    public string LicensePlate { get; set; } = string.Empty;
    public DateTime ArrivalTime { get; set; }
    public DateTime ExpectedDepartureTime { get; set; }
    public string Status { get; set; } = "Approved";

    public int ResidentId { get; set; }
    public ApplicationUser Resident { get; set; } = null!;
}
