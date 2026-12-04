using MedicalApiClean.Models;
using MedicalApiClean.Services;
using Microsoft.AspNetCore.Mvc;
using System.Linq; // Добавляем для метода .All()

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
        // 1. ПРОВЕРКА ФОРМАТА (До запроса в Госреестр!)
        if (pin.Length != 14 || !pin.All(c => char.IsDigit(c)))
        {
            return BadRequest(new { message = "ПИН должен состоять ровно из 14 цифр" });
        }

        try
        {
            // 2. Если ПИН правильный, идем в Госреестр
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