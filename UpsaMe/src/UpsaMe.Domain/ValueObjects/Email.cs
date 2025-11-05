using System.Text.RegularExpressions;
using UpsaMe.UpsaMe.Domain.Exceptions;

namespace UpsaMe.UpsaMe.Domain.ValueObjects;

/// <summary>
/// Representa un correo institucional válido de la UPSA.
/// Formato: aYYYYXXXXXX@estudiantes.upsa.edu.bo
/// Ejemplo: a2024123456@estudiantes.upsa.edu.bo
/// </summary>
public sealed partial class Email : IEquatable<Email>
{
    public string Value { get; }
    public int Year { get; }
    public int Serial { get; }

    // Expresión regular generada en tiempo de compilación (C# 11)
    [GeneratedRegex(@"^a(20\d{2})(\d{6})@estudiantes\.upsa\.edu\.bo$", RegexOptions.IgnoreCase)]
    private static partial Regex InstRegex();

    /// <summary>
    /// Constructor protegido para EF Core o inicialización manual.
    /// </summary>
    private Email(string value, int year, int serial)
    {
        Value = value;
        Year = year;
        Serial = serial;
    }

    /// <summary>
    /// Crea y valida un correo institucional UPSA.
    /// </summary>
    public static Email Create(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new DomainException("EMAIL_EMPTY", "El correo institucional no puede estar vacío.");

        var m = InstRegex().Match(input.Trim());
        if (!m.Success)
            throw new DomainException("EMAIL_INVALID", "El correo no cumple con el formato institucional UPSA (ej: a2024001234@estudiantes.upsa.edu.bo).");

        var year = int.Parse(m.Groups[1].Value);
        var serial = int.Parse(m.Groups[2].Value);
        return new Email(input.ToLowerInvariant(), year, serial);
    }

    /// <summary>
    /// Permite inicializar manualmente (no recomendado fuera de tests o EF).
    /// </summary>
    public Email(string raw) : this(Create(raw).Value, Create(raw).Year, Create(raw).Serial) { }

    public override string ToString() => Value;

    // Igualdad estructural (requerida por EF y ValueObjects)
    public bool Equals(Email? other)
        => other is not null && Value.Equals(other.Value, StringComparison.OrdinalIgnoreCase);

    public override bool Equals(object? obj) => obj is Email e && Equals(e);
    public override int GetHashCode() => Value.GetHashCode(StringComparison.OrdinalIgnoreCase);

    // Conversión implícita a string (para imprimir o logs)
    public static implicit operator string(Email email) => email.Value;
}
