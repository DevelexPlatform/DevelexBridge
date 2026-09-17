using System.Net.WebSockets;
using Bridge.Enums;
using Bridge.Models;
using Bridge.WebSockets;
using SuperSocket.WebSocket.Server;

namespace Bridge;

public partial class BridgeWindow
{
    private async Task OnDisconnectMessage(WebSocketSession session, WsIncomingDisconnectMessage message)
    {
        var responseTo = "disconnect";
        var tracker = EyeTracker;
        
        if (tracker == null || tracker.State == EyeTrackerState.Disconnected)
        {
            await WsErrorDeviceNotConnected(responseTo, message.Identifiers);
            return;
        }
        
        await WsBroadcaster.SendToAll(new WsOutgoingResponseMessage(responseTo, tracker, message.Identifiers, ResponseStatus.Processing));

        if (tracker.State == EyeTrackerState.Started)
        {
            await TryStop(tracker);
        }
        
        try
        {
            var result = await tracker.Disconnect();

            if (result)
            {
                await WsBroadcaster.SendToAll(new WsOutgoingResponseMessage(responseTo, tracker, message.Identifiers, ResponseStatus.Resolved));
            }
        }
        catch (Exception ex)
        {
            await WsBroadcaster.SendToAll(new WsOutgoingResponseMessage(responseTo, tracker, message.Identifiers, ResponseStatus.Rejected, ex.Message));
        }
        finally
        {
            if (EyeTracker == tracker)
            {
                EyeTracker = null;
            }
        }
    }
}