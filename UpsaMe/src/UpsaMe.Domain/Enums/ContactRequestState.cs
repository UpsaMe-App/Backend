namespace UpsaMe.UpsaMe.Domain.Enums;

/// <summary>
/// Estado de la solicitud de contacto entre dos estudiantes.
/// </summary>
public enum ContactRequestState
{
    Pending = 0,
    Accepted = 1,
    Rejected = 2,
    Withdrawn = 3 // cancelada por quien la envió
}