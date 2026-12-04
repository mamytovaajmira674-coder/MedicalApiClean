using Microsoft.EntityFrameworkCore;
using MedicalApiClean.Models;

namespace MedicalApiClean.Data;

public class MedicalDbContext : DbContext
{
    public MedicalDbContext(DbContextOptions<MedicalDbContext> options) : base(options) { }
    
    public DbSet<Patient> Patients { get; set; }
}