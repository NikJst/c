using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Npgsql;
public interface IChatService
{
    Task<(List<ChatRoomItem>? chatRoomItems, string? error)> GetRoomsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<List<ChatMessage>> GetMessagesAsync(Guid roomId, Guid userId, int limit = 50, CancellationToken cancellationToken = default);
    Task<(Guid? room, string? error)> CreateRoomAsync(Guid oneUserId, Guid twoUserId, CancellationToken cancellationToken = default);
    Task<ChatMessage> SendMessageAsync(Guid roomId, Guid senderId, string content, long? replyToMessageId = null, CancellationToken cancellationToken = default);
}

public class ChatService : IChatService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbContextFactory;
    private readonly ILogger<ChatService> _logger;
    private readonly IHubContext<ChatHub> hubContext;

    public ChatService(IDbContextFactory<ApplicationDbContext> dbContextFactory, ILogger<ChatService> logger, IHubContext<ChatHub> hubContext)
    {
        _dbContextFactory = dbContextFactory;
        _logger = logger;
        this.hubContext = hubContext;
    }
    public async Task<(List<ChatRoomItem>? chatRoomItems, string? error)> GetRoomsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var rooms = await db.ChatRooms
            .AsNoTracking()
            .Where(room => room.OneUserId == userId || room.TwoUserId == userId)
            .Include(room => room.User1)
            .Include(room => room.User2)
            .OrderByDescending(room => room.CreatedAt)
            .ToListAsync(cancellationToken);

        if (rooms is null)
        {
            return (null, "У вас нет диалогов");
        }
        List<ChatRoomItem> chatRoomItems = rooms.Select(room =>
        {
            var otherUser = room.OneUserId == userId ? room.User2 : room.User1;
            var peerName = otherUser.Username?.Trim();
            if (string.IsNullOrEmpty(peerName))
            {
                peerName = otherUser.Name?.Trim();
            }
            return new ChatRoomItem
            {
                Id = room.Id,
                PeerName = peerName,
                Status = "Личный диалог",
                Messages = [],

            };
        }).ToList();
        return (chatRoomItems, null);
    }

    public async Task<List<ChatMessage>> GetMessagesAsync(Guid roomId, Guid userId, int limit = 50, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        await EnsureDialogAccessAsync(db, roomId, userId, cancellationToken); //сущетвует ли пользователь в чате

        var messages = await db.ChatMessages
            .AsNoTracking()
            .Where(message => message.RoomId == roomId)
            .Include(message => message.Sender)
            .OrderByDescending(message => message.SentAt)
            .ThenByDescending(message => message.Id)//дополнительная сортировка 
            .Take(limit)
            .ToListAsync(cancellationToken);

        messages.Reverse();
        return messages;
    }

    public async Task<(Guid? room, string? error)> CreateRoomAsync(Guid oneUserId, Guid twoUserId, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);


        Guid? roomId = await db.ChatRooms
            .Where(room =>
                (room.OneUserId == oneUserId && room.TwoUserId == twoUserId) ||
                (room.OneUserId == twoUserId && room.TwoUserId == oneUserId))
            .Select(room => (Guid?)room.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (roomId is not null)
        {
            return (roomId.Value, "Комната уже существует!"); //возвращаем комнату
        }


        var room = new ChatRoom
        {
            Id = Guid.NewGuid(),
            OneUserId = oneUserId,
            TwoUserId = twoUserId,
            CreatedAt = DateTimeOffset.UtcNow
        };
        db.ChatRooms.Add(room);
        await db.SaveChangesAsync(cancellationToken);
        return (room.Id, "Создание чата успешно завершено");
        //         catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        // {
        //     return (null, "Комната уже существует!");
        // }
    }

    public async Task<ChatMessage> SendMessageAsync(Guid roomId, Guid senderId, string content, long? replyToMessageId = null, CancellationToken cancellationToken = default)
    {

        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var message = new ChatMessage
        {
            RoomId = roomId,
            SenderId = senderId,
            Content = content.Trim(),
            SentAt = DateTimeOffset.UtcNow,
            ReplyToMessageId = replyToMessageId
        };

        db.ChatMessages.Add(message);
        await db.SaveChangesAsync(cancellationToken);
        return message; //возможно ничего не возвращать
    }

    private async Task EnsureDialogAccessAsync(
        ApplicationDbContext db,
        Guid roomId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var hasAccess = await db.ChatRooms
            .AnyAsync(
                room => room.Id == roomId &&
                    (room.OneUserId == userId || room.TwoUserId == userId),
                cancellationToken);
    }

}