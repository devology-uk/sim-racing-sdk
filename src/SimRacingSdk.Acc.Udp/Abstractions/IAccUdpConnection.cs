using SimRacingSdk.Acc.Udp.Messages;
using SimRacingSdk.Core.Messages;

namespace SimRacingSdk.Acc.Udp.Abstractions;

public interface IAccUdpConnection : IDisposable
{
    IObservable<BroadcastingEvent> BroadcastingEvents { get; }
    string CommandPassword { get; }
    string ConnectionIdentifier { get; }
    string ConnectionPassword { get; }
    IObservable<Connection> ConnectionStateChanges { get; }
    string DisplayName { get; }
    IObservable<EntryListUpdate> EntryListUpdates { get; }
    string IpAddress { get; }
    IObservable<LogMessage> LogMessages { get; }
    int Port { get; }

    /// <summary>Every message exactly as ACC sent it, so a session can be recorded and decoded again later.</summary>
    IObservable<byte[]> ReceivedMessages { get; }
    IObservable<RealtimeCarUpdate> RealTimeCarUpdates { get; }
    IObservable<RealtimeUpdate> RealTimeUpdates { get; }

    /// <summary>Every message exactly as it was sent to ACC.</summary>
    IObservable<byte[]> SentMessages { get; }
    IObservable<TrackDataUpdate> TrackDataUpdates { get; }
    int UpdateInterval { get; }

    /// <summary>
    ///     Blocks, retrying every couple of seconds, until ACC accepts the registration, which it only does while a
    ///     session is loaded. Throws <see cref="OperationCanceledException" /> if cancelled first.
    /// </summary>
    void Connect(bool autoDetect = true, CancellationToken cancellationToken = default);
    void RequestEntryList();

    /// <summary>
    ///     A replay ends when it reaches live time, so one that runs past the present is cut short. A car index of
    ///     -1 and empty camera names leave those choices to ACC.
    /// </summary>
    void RequestInstantReplay(float startSessionTimeMs,
        float durationMs,
        int initialFocusedCarIndex = -1,
        string initialCameraSet = "",
        string initialCamera = "");

    /// <summary>Asks for the track data; the entry list is requested again as soon as it arrives.</summary>
    void RequestTrackData();
    void SetActiveCamera(string cameraSetName, string cameraName);
    void SetActiveCamera(string cameraSetName, string cameraName, int carIndex);
    void SetFocus(int carIndex);
    void SetHudPage(string hudPage);
    void Stop();
}