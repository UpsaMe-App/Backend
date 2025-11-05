namespace UpsaMe.UpsaMe.Application.Features.Threads.Queries;

/// <summary>
/// Consulta para obtener los detalles completos de un thread de chat,
/// incluyendo los últimos mensajes.
/// </summary>
public sealed class GetThreadQuery
{
    /// <summary>ID del thread a consultar.</summary>
    public Guid ThreadId { get; init; }

    /// <summary>Cantidad máxima de mensajes recientes a incluir (por defecto 50).</summary>
    public int TakeLastMessages { get; init; } = 50;
}