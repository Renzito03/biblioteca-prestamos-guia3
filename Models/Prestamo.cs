using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models;

public class Prestamo : IValidatableObject
{
    public static readonly string[] Tipos = { "Estudiante", "Docente", "Externo" };

    // Días máximos de préstamo según el tipo de lector
    public static int LimiteDias(string? tipo) => tipo switch
    {
        "Estudiante" => 7,
        "Docente" => 15,
        "Externo" => 3,
        _ => 0
    };

    [Required(ErrorMessage = "Escribe el código del lector.")]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "El código debe tener exactamente 6 dígitos (ejemplo: 123456).")]
    [Display(Name = "Código del lector")]
    public string CodigoLector { get; set; } = "";

    [Required(ErrorMessage = "Escribe el nombre del lector.")]
    [StringLength(60, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 60 caracteres.")]
    [Display(Name = "Nombre del lector")]
    public string NombreLector { get; set; } = "";

    [Required(ErrorMessage = "Elige el tipo de lector.")]
    [Display(Name = "Tipo de lector")]
    public string TipoLector { get; set; } = "";

    [Required(ErrorMessage = "Escribe el título del libro.")]
    [StringLength(100, ErrorMessage = "El título no puede pasar de 100 caracteres.")]
    [Display(Name = "Título del libro")]
    public string TituloLibro { get; set; } = "";

    [Required(ErrorMessage = "Escribe el código del ejemplar.")]
    [RegularExpression(@"^[A-Za-z]{3}-\d{4}$", ErrorMessage = "Formato incorrecto. Usa 3 letras, guion y 4 dígitos (ejemplo: LIB-0042).")]
    [Display(Name = "Código del ejemplar")]
    public string CodigoEjemplar { get; set; } = "";

    [Required(ErrorMessage = "Elige la fecha de préstamo.")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    [Display(Name = "Fecha de préstamo")]
    public DateTime? FechaPrestamo { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Elige la fecha de devolución.")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    [Display(Name = "Fecha de devolución")]
    public DateTime? FechaDevolucion { get; set; }

    // Validaciones que dependen de varios campos (se ejecutan en el servidor)
    public IEnumerable<ValidationResult> Validate(ValidationContext ctx)
    {
        if (!string.IsNullOrEmpty(TipoLector) && !Tipos.Contains(TipoLector))
            yield return new ValidationResult("Elige Estudiante, Docente o Externo.", new[] { nameof(TipoLector) });

        if (FechaPrestamo is { } p && p.Date > DateTime.Today)
            yield return new ValidationResult("La fecha de préstamo no puede ser futura. Elige hoy o una fecha anterior.", new[] { nameof(FechaPrestamo) });

        if (FechaPrestamo is { } pr && FechaDevolucion is { } d)
        {
            if (d.Date <= pr.Date)
                yield return new ValidationResult("La devolución debe ser posterior a la fecha de préstamo.", new[] { nameof(FechaDevolucion) });
            else if (Tipos.Contains(TipoLector) && (d.Date - pr.Date).Days > LimiteDias(TipoLector))
                yield return new ValidationResult(
                    $"Un {TipoLector.ToLower()} puede llevarse el libro máximo {LimiteDias(TipoLector)} días. Elige una fecha hasta el {pr.Date.AddDays(LimiteDias(TipoLector)):dd/MM/yyyy}.",
                    new[] { nameof(FechaDevolucion) });
        }
    }

    // ---- Cálculos para el listado ----
public int DiasQueFaltan => FechaDevolucion.HasValue
    ? (FechaDevolucion.Value.Date - DateTime.Today).Days
    : 0;
    public bool Vencido => DiasQueFaltan < 0;
}
