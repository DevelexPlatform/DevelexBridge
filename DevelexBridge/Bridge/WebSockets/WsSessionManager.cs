using System.Collections.Concurrent;
using SuperSocket.WebSocket.Server;

namespace Bridge.WebSockets;

public static class WsSessionManager
{
    private static readonly ConcurrentDictionary<string, WebSocketSession> Sessions = new();
    
    public static void Add(WebSocketSession session) => Sessions[session.SessionID] = session;
    public static bool Remove(string sessionId) => Sessions.TryRemove(sessionId, out _);
    public static bool Remove(WebSocketSession session) => Remove(session.SessionID);
    public static IEnumerable<WebSocketSession> GetAll() => Sessions.Values;
}