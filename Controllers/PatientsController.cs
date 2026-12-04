using MedicalApiClean.Data;
using MedicalApiClean.Models;
using MedicalApiClean.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace MedicalApiClean.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController : ControllerBase
{
    private readonly MedicalDbContext _db;
    private readonly IGosReestr _gosReestr;

    public PatientsController(MedicalDbContext db, IGosReestr gosReestr)
    {
        _db = db;
        _gosReestr = gosReestr;
    }

    [HttpPost]
    public async Task<ActionResult<Patient>> RegisterPatient([FromBody] string pin)
    {
        // 1. Проверка формата ПИН
        if (pin.Length != 14 || !pin.All(c => char.IsDigit(c)))
        {
            return BadRequest(new { message = "ПИН должен состоять ровно из 14 цифр" });
        }

        // 2. Проверка на дубликат (нельзя зарегистрировать один ПИН дважды)
        bool alreadyExists = await _db.Patients.AnyAsync(p => p.Pin == pin);
        if (alreadyExists)
        {
            return BadRequest(new { message = "Пациент с таким ПИН уже зарегистрирован" });
        }

        Citizen? citizen = null;
        try
        {
            // 3. Берем ФИО и дату из Госреестра
            citizen = await _gosReestr.FindAsync(pin);
            if (citizen == null)
            {
                return BadRequest(new { message = $"Гражданин с ПИН {pin} не найден в Госреестре" });
            }
        }
        catch (GosReestrUnavailableException)
        {
            // 4. Если Госреестр не отвечает, возвращаем 503
            return StatusCode(503, "Госреестр временно недоступен. Регистрация невозможна.");
        }

        // 5. Создаем пациента с данными из Госреестра и сохраняем в базу
        var patient = new Patient
        {
            Pin = citizen.Pin,
            Name = citizen.Name,
            BirthDate = citizen.BirthDate
        };

        _db.Patients.Add(patient);
        await _db.SaveChangesAsync();

        return Ok(patient);
    }
}