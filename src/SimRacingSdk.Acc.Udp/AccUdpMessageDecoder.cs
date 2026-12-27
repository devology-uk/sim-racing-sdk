using SimRacingSdk.Acc.Udp.Abstractions;
using SimRacingSdk.Acc.Udp.Messages;

namespace SimRacingSdk.Acc.Udp;

public class AccUdpMessageDecoder : IAccUdpMessageDecoder
{
    private readonly AccUdpMessageHandler accUdpMessageHandler;

    public AccUdpMessageDecoder(string sourceName)
    {
        this.accUdpMessageHandler = new AccUdpMessageHandler(sourceName);
    }

    public IObservable<BroadcastingEvent> BroadcastingEvents => this.accUdpMessageHandler.BroadcastingEvents;
    public IObservable<EntryListUpdate> EntryListUpdates => this.accUdpMessageHandler.EntryListUpdates;
    public IObservable<RealtimeCarUpdate> RealTimeCarUpdates => this.accUdpMessageHandler.RealTimeCarUpdates;
    public IObservable<RealtimeUpdate> RealTimeUpdates => this.accUdpMessageHandler.RealTimeUpdates;
    public IObservable<TrackDataUpdate> TrackDataUpdates => this.accUdpMessageHandler.TrackDataUpdates;

    public void Decode(byte[] message)
    {
        using var stream = new MemoryStream(message);
        using var reader = new BinaryReader(stream);
        this.accUdpMessageHandler.ProcessMessage(reader);
    }
}
