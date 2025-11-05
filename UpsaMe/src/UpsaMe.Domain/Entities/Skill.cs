namespace UpsaMe.UpsaMe.Domain.Entities;

/// <summary>Materias destacadas con promedio del alumno.</summary>
public class Skill
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = default!;

    /// <summary>Nombre de la materia (máx ~120 chars recomendado en config).</summary>
    public string SubjectName { get; set; } = default!;

    /// <summary>Promedio (ej. 0..100 o 0..10). Define escala en UI.</summary>
    public decimal Average { get; set; }
}