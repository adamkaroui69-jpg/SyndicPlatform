using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Syndic.Domain.Entities;
using Syndic.Domain.Interfaces;
using System.Security.Claims;

namespace Syndic.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class SmartResidenceController : ControllerBase
{
    private readonly IRepository<MaintenanceIssue> _maintenanceRepository;
    private readonly IRepository<VisitorParkingReservation> _parkingRepository;
    private readonly IRepository<PackageDelivery> _packageRepository;
    private readonly IRepository<VotingCampaign> _votingRepository;
    private readonly IRepository<ResidenceEvent> _eventRepository;

    public SmartResidenceController(
        IRepository<MaintenanceIssue> maintenanceRepository,
        IRepository<VisitorParkingReservation> parkingRepository,
        IRepository<PackageDelivery> packageRepository,
        IRepository<VotingCampaign> votingRepository,
        IRepository<ResidenceEvent> eventRepository)
    {
        _maintenanceRepository = maintenanceRepository;
        _parkingRepository = parkingRepository;
        _packageRepository = packageRepository;
        _votingRepository = votingRepository;
        _eventRepository = eventRepository;
    }

    [HttpPost("maintenance")]
    public async Task<IActionResult> ReportMaintenanceIssue([FromBody] MaintenanceIssue issue)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        issue.ReportedById = userId;
        issue.ReportedAt = DateTime.UtcNow;
        issue.Status = "Pending";
        await _maintenanceRepository.AddAsync(issue);
        return Ok(issue);
    }

    [HttpPost("parking")]
    public async Task<IActionResult> ReserveParking([FromBody] VisitorParkingReservation reservation)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        reservation.ResidentId = userId;
        reservation.Status = "Approved";
        await _parkingRepository.AddAsync(reservation);
        return Ok(reservation);
    }

    [HttpGet("packages")]
    public async Task<IActionResult> GetMyPackages()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        var packages = await _packageRepository.GetAllAsync();
        return Ok(packages.Where(p => p.ResidentId == userId));
    }

    [HttpGet("voting")]
    public async Task<IActionResult> GetActiveCampaigns()
    {
        var campaigns = await _votingRepository.GetAllAsync();
        return Ok(campaigns.Where(c => c.IsActive && c.EndDate > DateTime.UtcNow));
    }

    [HttpGet("events")]
    public async Task<IActionResult> GetEvents()
    {
        var events = await _eventRepository.GetAllAsync();
        return Ok(events.OrderBy(e => e.EventDate));
    }
}
