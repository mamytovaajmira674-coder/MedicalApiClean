namespace MedicalApiClean.Models;

public class Patient
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public DateOnly BirthDate { get; set; }
    public string Pin { get; set; } = ""; // <--- Новое свойство
}