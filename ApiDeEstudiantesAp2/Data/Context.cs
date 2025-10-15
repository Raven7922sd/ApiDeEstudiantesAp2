using EstudiantesApiAP2.Models;
using Microsoft.EntityFrameworkCore;

namespace EstudiantesApiAP2.Data;

public class Context : DbContext
{
    public Context(DbContextOptions<Context> options) : base(options) { }

    public DbSet<Estudiantes> Estudiantes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var staticSeedDate = new DateTime(2025, 10, 14, 10, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<Estudiantes>().HasData(
            new Estudiantes
            {
                EstudianteId = 1,
                EstudianteNombre = "Danielvi",
                EstudianteEdad = 20,
                EstudianteCarrera = "Ingeniería en sistemas y cómputos",
                Fecha = staticSeedDate,
            },
        new Estudiantes
        {
            EstudianteId = 2,
            EstudianteNombre = "Esmailin",
            EstudianteEdad = 23,
            EstudianteCarrera = "Ingeniería en sistemas y cómputos",
            Fecha = staticSeedDate,
        },
        new Estudiantes
        {
            EstudianteId = 3,
            EstudianteNombre = "Malvin",
            EstudianteEdad = 21,
            EstudianteCarrera = "Ingeniería en sistemas y cómputos",
            Fecha = staticSeedDate,
        }
        );
    }
}