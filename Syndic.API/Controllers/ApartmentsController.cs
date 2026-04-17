using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Syndic.Domain.Entities;
using Syndic.Domain.Interfaces;

namespace Syndic.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ApartmentsController : ControllerBase
{
    private readonly IRepository<Apartment> _apartmentRepository;

    public ApartmentsController(IRepository<Apartment> apartmentRepository)
    {
        _apartmentRepository = apartmentRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetApartments()
    {
        var apartments = await _apartmentRepository.GetAllAsync();
        return Ok(apartments);
    }

    [HttpPost]
    public async Task<IActionResult> AddApartment([FromBody] Apartment apartment)
    {
        await _apartmentRepository.AddAsync(apartment);
        return CreatedAtAction(nameof(GetApartments), new { id = apartment.Id }, apartment);
    }
}
