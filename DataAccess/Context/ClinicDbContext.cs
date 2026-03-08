using DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Context;

// DbContext es el corazón de EF - representa la sesión con la base de datos
// Gestiona conexiones, traduce LINQ a SQL y rastrea cambios en los objetos
public class ClinicDbContext : DbContext
{


    public ClinicDbContext(DbContextOptions<ClinicDbContext> options)
        : base(options) { }

    public DbSet<Doctor> Doctors { get; set; }

    // Se ejecuta una sola vez cuando EF construye el modelo interno
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Doctor>(entity =>
        {
            //Validacion de los datos
            entity.HasKey(d => d.Id);
            entity.Property(d => d.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(d => d.LastName).IsRequired().HasMaxLength(100);
            entity.Property(d => d.Specialty).HasMaxLength(150);
            entity.Property(d => d.Email).HasMaxLength(200);
            entity.ToTable("Doctors");
        });
    }
}