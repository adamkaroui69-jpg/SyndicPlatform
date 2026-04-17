using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Syndic.Domain.Entities;
using Syndic.Domain.Interfaces;

namespace Syndic.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class DonationsController : ControllerBase
{
    private readonly IRepository<Donation> _donationRepository;

    public DonationsController(IRepository<Donation> donationRepository)
    {
        _donationRepository = donationRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetDonations()
    {
        var donations = await _donationRepository.GetAllAsync();
        return Ok(donations);
    }

    [HttpPost]
    public async Task<IActionResult> AddDonation([FromBody] Donation donation)
    {
        donation.Date = DateTime.Now;
        await _donationRepository.AddAsync(donation);
        return CreatedAtAction(nameof(GetDonations), new { id = donation.Id }, donation);
    }
}
