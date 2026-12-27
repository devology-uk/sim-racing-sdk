using SimRacingSdk.Acc.Udp.Messages;

namespace SimRacingSdk.Acc.Udp.Abstractions;

/// <summary>
///     Turns messages recorded from <see cref="IAccUdpConnection.ReceivedMessages" /> back into the updates a live
///     connection would have raised, without needing ACC.
/// </summary>
public interface IAccUdpMessageDecoder
{
    IObservable<BroadcastingEvent> BroadcastingEvents { get; }
    IObservable<EntryListUpdate> EntryListUpdates { get; }
    IObservable<RealtimeCarUpdate> RealTimeCarUpdates { get; }
    IObservable<RealtimeUpdate> RealTimeUpdates { get; }
    IObservable<TrackDataUpdate> TrackDataUpdates { get; }

    void Decode(byte[] message);
}
