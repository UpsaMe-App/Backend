namespace UpsaMe.UpsaMe.Domain.Enums;

/// <summary>
/// Estado del Post (notita).
/// </summary>
public enum PostState
{
    Draft = 0,         // guardado, aún no publicado
    Published = 1,     // visible públicamente, pero aún sin interacción
    Open = 2,          // publicado y con solicitudes en curso
    Matched = 3,       // ya tiene una solicitud aceptada
    Closed = 4,        // trato cerrado
    Deleted = 5        // eliminado (soft delete)
}
