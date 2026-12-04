using MedicalApiClean.Models;

namespace MedicalApiClean.Services;

public class FakeGosReestr : IGosReestr
{
    private readonly List<Citizen> _citizens = new List<Citizen>
    {
        new Citizen { Pin = "21203199850123", Name = "Айбек Асанов", BirthDate = new DateOnly(1998, 3, 12) },
        new Citizen { Pin = "12507200350456", Name = "Нургуль Токтосунова", BirthDate = new DateOnly(2003, 7, 25) },
        new Citizen { Pin = "20211198500789", Name = "Бакыт Жумабаев", BirthDate = new DateOnly(1985, 11, 2) }
    };

    public async Task<Citizen?> FindAsync(string pin)
    {
        await Task.Delay(1500);

        if (pin == "20101200000000")
        {
            throw new GosReestrUnavailableException();
        }

        return _citizens.FirstOrDefault(c => c.Pin == pin);
    }
}