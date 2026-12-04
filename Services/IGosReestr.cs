using MedicalApiClean.Models;

namespace MedicalApiClean.Services;

public interface IGosReestr
{
    Task<Citizen?> FindAsync(string pin);
}