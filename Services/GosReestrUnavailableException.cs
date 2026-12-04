namespace MedicalApiClean.Services;

public class GosReestrUnavailableException : Exception
{
    public GosReestrUnavailableException() : base("Госреестр не отвечает")
    {
    }
}