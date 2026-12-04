using Microsoft.AspNetCore.Mvc;
using MedicalApiClean.Services;
using MedicalApiClean.Models;

namespace MedicalApiClean.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GosReestrController : ControllerBase
{
    private readonly IGosReestr _gosReestr;

    public GosReestrController(IGosReestr gosReestr)
    {
        _gosReestr = gosReestr;
    }

    [HttpGet("{pin}")]
    public async Task<ActionResult<Citizen>> GetByPin(string pin)
    {
        try
        {
            var citizen = await _gosReestr.FindAsync(pin);
            if (citizen == null)
            {
                return NotFound(new { message = $"Гражданин с ПИН {pin} не найден" });
            }
            return Ok(citizen);
        }
        catch (GosReestrUnavailableException ex)
        {
            return StatusCode(503, new { message = ex.Message });
        }
    }
}