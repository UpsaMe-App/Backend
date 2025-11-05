namespace UpsaMe.UpsaMe.Domain.Exceptions;

/// <summary>
/// Excepción base para errores de dominio.
/// Usada cuando una operación viola una regla de negocio o invariante.
/// </summary>
public class DomainException : Exception
{
    /// <summary>
    /// Código o clave del error (opcional, útil para logs o traducciones).
    /// </summary>
    public string? Code { get; }

    public DomainException() { }

    public DomainException(string message) : base(message) { }

    public DomainException(string message, Exception innerException)
        : base(message, innerException) { }

    public DomainException(string code, string message) : base(message)
    {
        Code = code;
    }
}