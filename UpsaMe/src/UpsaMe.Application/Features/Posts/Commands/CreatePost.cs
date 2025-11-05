namespace UpsaMe.UpsaMe.Application.Features.Posts.Commands;

/// <summary>
/// Crea un Post (notita de requerimiento). El autor se toma del contexto (ICurrentUserService).
/// </summary>
public sealed record CreatePostCommand(
    Guid? CareerId,        // carrera opcional (si el usuario aún no la tiene en perfil)
    string Subject,        // Materia
    string Topic,          // Tema específico
    string Teacher,        // Docente
    string? Message = null // texto libre opcional
);
