using System.Collections.Concurrent;

namespace API.Security;

public sealed class SessionStore
{
    private readonly ConcurrentDictionary<string, int> _sessions = new();

    public string Create(int userId)
    {
        var token = Guid.NewGuid().ToString("N");
        _sessions[token] = userId;
        return token;
    }

    public int? GetUserId(string? authorization)
    {
        if (string.IsNullOrWhiteSpace(authorization) || !authorization.StartsWith("Bearer "))
            return null;

        return _sessions.TryGetValue(authorization[7..].Trim(), out var userId) ? userId : null;
    }
}
