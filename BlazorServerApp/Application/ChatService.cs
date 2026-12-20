using System.ComponentModel.DataAnnotations;
using System.Linq.Dynamic.Core;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Npgsql;
public interface IChatService
{
    Task<(List<ChatRoomItem>? chatRoomItems, string? error)> GetRoomsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<List<MessageItem>> GetMessagesAsync(Guid roomId, Guid userId, int limit = 50, CancellationToken cancellationToken = default);
    Task<(Guid room, string? error)> CreateRoomAsync(Guid oneUserId, Guid twoUserId, CancellationToken cancellationToken = default);
    Task<(MessageItem?, string? error)> SendMessageAsync(MessageItem messageItem);
}

public class ChatService : IChatService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbContextFactory;
    private readonly ILogger<ChatService> _logger;
    private readonly IHubContext<ChatHub> hubContext;
    private readonly AuthenticationStateProvider authenticationStateProvider;

    public ChatService(IDbContextFactory<ApplicationDbContext> dbContextFactory, ILogger<ChatService> logger, IHubContext<ChatHub> hubContext, AuthenticationStateProvider authenticationStateProvider)
    {
        _dbContextFactory = dbContextFactory;
        _logger = logger;
        this.authenticationStateProvider = authenticationStateProvider;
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

    public async Task<List<MessageItem>> GetMessagesAsync(Guid roomId, Guid userId, int limit = 50, CancellationToken cancellationToken = default)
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
//теперь возвращаем дто а не модель!
.Select(message => new MessageItem(roomId, message.Content, message.SenderId))
            .ToListAsync(cancellationToken);

        messages.Reverse();

        return messages;
    }

    public async Task<(Guid room, string? error)> CreateRoomAsync(Guid oneUserId, Guid twoUserId, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);


        Guid roomId = await db.ChatRooms
            .Where(room =>
                (room.OneUserId == oneUserId && room.TwoUserId == twoUserId) ||
                (room.OneUserId == twoUserId && room.TwoUserId == oneUserId))
            .Select(room => room.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (roomId != Guid.Empty)
        {
            return (roomId, "Комната уже существует!"); //возвращаем комнату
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

    //создать дто под это 
    public async Task<(MessageItem?, string? error)> SendMessageAsync(MessageItem messageItem)
    {
        var authenticationState = await authenticationStateProvider.GetAuthenticationStateAsync();
        var userId = authenticationState.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (Guid.TryParse(userId, out var result) && result == Guid.Empty)
        {
            return (null, "не удалось получить userid");
        }

        // Запускаем все атрибуты валидации (включая NotEqualTo и Compare)
        var validationResults = new List<ValidationResult>();
        // Чтобы привязать поле к контексту в дто
        var context = new ValidationContext(messageItem);

        if (!Validator.TryValidateObject(messageItem, context, validationResults, validateAllProperties: true))
        {
            // Возвращаем текст первой найденной ошибки
            return (null, validationResults[0].ErrorMessage);
        }

        await using var db = await _dbContextFactory.CreateDbContextAsync();

        var message = new ChatMessage
        {
            RoomId = messageItem.RoomId,
            SenderId = result,
            Content = messageItem.Message.Trim(),
            SentAt = DateTimeOffset.UtcNow,
        };

        db.ChatMessages.Add(message);
        await db.SaveChangesAsync();
        return (messageItem, null); //возможно ничего не возвращать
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