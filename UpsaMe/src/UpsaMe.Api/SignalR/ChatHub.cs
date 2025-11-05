using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using UpsaMe.UpsaMe.Domain.Entities;
using UpsaMe.UpsaMe.Infrastructure.Persistence;

namespace UpsaMe.UpsaMe.Api.SignalR;

[Authorize] // requiere JWT
public class ChatHub : Hub
{
    private readonly UpsaMeDbContext _db;

    public ChatHub(UpsaMeDbContext db) => _db = db;

    // Nombre del grupo para un hilo concreto
    private static string GroupFor(Guid threadId) => $"thread:{threadId:N}";

    private Guid GetUserId() =>
        Guid.Parse(Context.User?.FindFirst("sub")?.Value
                   ?? Context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value!);

    /// <summary>Unirse a un hilo de chat (crea la subscripción al grupo).</summary>
    public async Task JoinThread(Guid threadId, CancellationToken ct = default)
    {
        var me = GetUserId();

        // Validar que el usuario pertenece al hilo
        var t = await _db.ChatThreads
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == threadId && (x.UserAId == me || x.UserBId == me), ct);

        if (t is null)
            throw new HubException("No tienes acceso a este hilo.");

        await Groups.AddToGroupAsync(Context.ConnectionId, GroupFor(threadId));
        await Clients.Caller.SendAsync("Joined", threadId);
    }

    /// <summary>Enviar mensaje a un hilo. Broadcast a todos en el grupo.</summary>
    public async Task SendMessage(Guid threadId, string body, CancellationToken ct = default)
    {
        var me = GetUserId();

        var t = await _db.ChatThreads.FirstOrDefaultAsync(x => x.Id == threadId, ct);
        if (t is null) throw new HubException("Thread no existe.");
        if (t.IsClosed) throw new HubException("Thread cerrado.");
        if (t.UserAId != me && t.UserBId != me) throw new HubException("No tienes acceso.");

        var msg = new ChatMessage
        {
            Id = Guid.NewGuid(),
            ThreadId = t.Id,
            SenderId = me,
            Body = body.Trim(),
            SentAt = DateTime.UtcNow
        };

        _db.ChatMessages.Add(msg);
        await _db.SaveChangesAsync(ct);

        // Notificar a todos los conectados al grupo del hilo
        await Clients.Group(GroupFor(threadId)).SendAsync("MessageReceived", new
        {
            id = msg.Id,
            threadId = msg.ThreadId,
            senderId = msg.SenderId,
            body = msg.Body,
            sentAt = msg.SentAt
        });
    }

    /// <summary>Marcar como visto el último mensaje del hilo.</summary>
    public async Task MarkSeen(Guid threadId, Guid messageId, CancellationToken ct = default)
    {
        var me = GetUserId();

        var t = await _db.ChatThreads.FirstOrDefaultAsync(x => x.Id == threadId, ct);
        if (t is null || (t.UserAId != me && t.UserBId != me)) throw new HubException("No tienes acceso.");

        var msg = await _db.ChatMessages.FirstOrDefaultAsync(m => m.Id == messageId && m.ThreadId == threadId, ct);
        if (msg is null) return;

        // Solo el receptor marca visto
        if (msg.SenderId != me && msg.SeenAt is null)
        {
            msg.SeenAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);

            await Clients.Group(GroupFor(threadId)).SendAsync("MessageSeen", new
            {
                threadId,
                messageId,
                seenAt = msg.SeenAt
            });
        }
    }

    /// <summary>Indicador de escritura (“typing…”).</summary>
    public async Task Typing(Guid threadId, bool isTyping)
    {
        var me = GetUserId();
        await Clients.Group(GroupFor(threadId)).SendAsync("Typing", new
        {
            threadId,
            userId = me,
            isTyping
        });
    }

    // Opcional: al conectar o desconectar
    public override Task OnConnectedAsync() => base.OnConnectedAsync();
    public override Task OnDisconnectedAsync(Exception? exception) => base.OnDisconnectedAsync(exception);
}
