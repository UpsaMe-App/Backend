namespace UpsaMe.UpsaMe.Application.Features.Threads.Commands;

/// <summary>
/// Abre (o devuelve) un hilo de chat 1:1 entre el usuario actual y otro usuario.
/// Si ya existe un thread activo para ese par (y opcionalmente para el Post/ContactRequest), lo reusa.
/// </summary>
public sealed record OpenThreadIfNotExistsCommand(
    Guid OtherUserId,                 // el otro participante
    Guid? PostId = null,              // opcional: contexto del post
    Guid? ContactRequestId = null     // opcional: contexto de la solicitud de contacto
);