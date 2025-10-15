using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EstudiantesApiAP2.Models;

public class Estudiantes
{
    [Key]
    public int EstudianteId { get; set; }

    [Required]
    [MaxLength(100, ErrorMessage = "Este campo no debe tener más de 60 carácteres")]
    public string EstudianteNombre { get; set; }

    [Required(ErrorMessage = "Este campo es obligatorio")]
    [Range(1,90, ErrorMessage ="Solo valores numéricos")]
    public int EstudianteEdad { get; set; }

    [Required]
    [MaxLength(100, ErrorMessage = "Este campo no debe tener más de 30 carácteres")]
    public string EstudianteCarrera { get; set; }

    public DateTime Fecha { get; set; }=DateTime.Now;
}
