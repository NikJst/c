using System.Collections.Concurrent;

public class OnlineUsers
{
    private readonly ConcurrentDictionary<string, string> _connections = new();

    public IEnumerable<KeyValuePair<string, string>> Users => _connections;

    public async Task Add(string connectionId, string userId)
    {
        _connections[connectionId] = userId;
    }
    public async Task<HashSet<Guid>> GetValue()
    {
        HashSet<Guid> online = new();
        foreach (var user in _connections)
        {
            online.Add(Guid.Parse(user.Value));
        }
                if(online == null) Console.WriteLine("NULL");
                return online;
    }
    public void Remove(string connectionId)
    {
        _connections.TryRemove(connectionId, out _);
    }
   
}