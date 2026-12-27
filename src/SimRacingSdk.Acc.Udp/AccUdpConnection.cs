#nullable disable

using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using SimRacingSdk.Acc.Udp.Abstractions;
using SimRacingSdk.Acc.Udp.Messages;
using SimRacingSdk.Core.Enums;
using SimRacingSdk.Core.Messages;

namespace SimRacingSdk.Acc.Udp;

public class AccUdpConnection : IAccUdpConnection
{
    private static readonly TimeSpan RegistrationFailureLogInterval = TimeSpan.FromSeconds(30);

    private readonly AccUdpMessageHandler accUdpMessageHandler;
    private readonly IPEndPoint ipEndPoint;
    private readonly Subject<byte[]> receivedMessageSubject = new();
    private readonly CompositeDisposable subscriptionSink = new();

    private bool isConnected;
    private bool isDisposed;
    private volatile bool isStopped;
    private Task listenerTask;
    private int shutdownCount;
    private UdpClient udpClient;

    public AccUdpConnection(string ipAddress,
        int port,
        string displayName,
        string connectionPassword,
        string commandPassword,
        int updateInterval = 100)
    {
        this.IpAddress = ipAddress;
        this.Port = port;
        this.DisplayName = displayName;
        this.ConnectionPassword = connectionPassword;
        this.CommandPassword = commandPassword;
        this.UpdateInterval = updateInterval;
        this.ConnectionIdentifier = $"{this.IpAddress}:{this.Port}";
        this.ipEndPoint = IPEndPoint.Parse(this.ConnectionIdentifier);

        this.accUdpMessageHandler = new AccUdpMessageHandler(this.ConnectionIdentifier);
    }

    public IObservable<BroadcastingEvent> BroadcastingEvents => this.accUdpMessageHandler.BroadcastingEvents.AsObservable();
    public string CommandPassword { get; }
    public IObservable<Connection> ConnectionStateChanges => this.accUdpMessageHandler.ConnectionStateChanges;
    public string ConnectionIdentifier { get; }
    public string ConnectionPassword { get; }
    public string DisplayName { get; }
    public IObservable<EntryListUpdate> EntryListUpdates => this.accUdpMessageHandler.EntryListUpdates;
    public string IpAddress { get; }
    public IObservable<LogMessage> LogMessages => this.accUdpMessageHandler.LogMessages;
    public int Port { get; }
    public IObservable<RealtimeCarUpdate> RealTimeCarUpdates => this.accUdpMessageHandler.RealTimeCarUpdates;
    public IObservable<RealtimeUpdate> RealTimeUpdates => this.accUdpMessageHandler.RealTimeUpdates;
    public IObservable<byte[]> ReceivedMessages => this.receivedMessageSubject.AsObservable();
    public IObservable<byte[]> SentMessages => this.accUdpMessageHandler.DispatchedMessages;
    public IObservable<TrackDataUpdate> TrackDataUpdates => this.accUdpMessageHandler.TrackDataUpdates;
    public int UpdateInterval { get; }

    public void Connect(bool autoDetect = true, CancellationToken cancellationToken = default)
    {
        this.subscriptionSink.Add(
            this.accUdpMessageHandler.ConnectionStateChanges.Subscribe(this.OnNextConnectionStateChange));
        this.subscriptionSink.Add(
            this.accUdpMessageHandler.DispatchedMessages.Subscribe(this.OnNextDispatchedMessage));
        this.subscriptionSink.Add(
            this.accUdpMessageHandler.TrackDataUpdates.Subscribe(this.OnNextTrackDataUpdate));

        try
        {
            if(autoDetect)
            {
                this.WaitUntilRegistered(cancellationToken);
            }

            if(this.isStopped)
            {
                this.Shutdown();
                return;
            }

            this.listenerTask = this.HandleMessages();
            this.accUdpMessageHandler.RequestTrackData();
        }
        catch(OperationCanceledException)
        {
            this.Shutdown();
            throw;
        }
        catch(Exception exception)
        {
            this.LogMessage(LoggingLevel.Error, exception.Message);
            Debug.WriteLine(exception.Message);
            throw;
        }
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
        this.Dispose(true);
    }

    public void RequestEntryList()
    {
        this.accUdpMessageHandler.RequestEntryList();
    }

    public void RequestInstantReplay(float startSessionTimeMs,
        float durationMs,
        int initialFocusedCarIndex = -1,
        string initialCameraSet = "",
        string initialCamera = "")
    {
        this.accUdpMessageHandler.RequestInstantReplay(startSessionTimeMs,
            durationMs,
            initialFocusedCarIndex,
            initialCameraSet,
            initialCamera);
    }

    public void RequestTrackData()
    {
        this.accUdpMessageHandler.RequestTrackData();
    }

    public void SetActiveCamera(string cameraSetName, string cameraName)
    {
        this.accUdpMessageHandler.SetCamera(cameraSetName, cameraName);
    }

    public void SetActiveCamera(string cameraSetName, string cameraName, int carIndex)
    {
        this.accUdpMessageHandler.SetFocus((ushort)carIndex, cameraSetName, cameraName);
    }

    public void SetFocus(int carIndex)
    {
        this.accUdpMessageHandler.SetFocus((ushort)carIndex);
    }

    public void SetHudPage(string hudPage)
    {
        this.accUdpMessageHandler.RequestHUDPage(hudPage);
    }

    // While registration is still in progress there is no client yet, so Connect shuts down once it finishes;
    // otherwise a registration accepted after stopping would never be released.
    public void Stop()
    {
        this.isStopped = true;
        if(this.udpClient != null)
        {
            this.Shutdown();
        }
    }

    protected virtual void Dispose(bool disposing)
    {
        if(this.isDisposed)
        {
            return;
        }

        if(disposing)
        {
            try
            {
                this.Stop();
            }
            catch(Exception exception)
            {
                this.LogMessage(LoggingLevel.Error, exception.Message);
                Debug.WriteLine(exception);
            }
        }

        this.isDisposed = true;
    }

    private UdpClient CreateUdpClient(IPEndPoint ipEndPoint)
    {
        var client = new UdpClient();
        client.Client.ReceiveTimeout = 5000;
        client.Connect(ipEndPoint);
        return client;
    }

    private async Task HandleMessages()
    {
        this.LogMessage(LoggingLevel.Information, "Processing messages from ACC...");

        while(!this.isStopped)
        {
            await this.ProcessNextMessage();
        }
    }

    private void LogMessage(LoggingLevel level, string content)
    {
        this.accUdpMessageHandler.LogMessage(level, content, nameof(AccUdpConnection));
    }

    // A closed port means ACC is not broadcasting (no session loaded). A timeout means ACC is listening but
    // not answering, which happens when earlier clients closed without unregistering.
    private void LogRegistrationFailure(SocketException socketException)
    {
        var reason = socketException.SocketErrorCode == SocketError.TimedOut
                         ? "ACC is listening but did not answer - it may still be holding earlier connections; loading a new session or restarting ACC clears them"
                         : $"ACC is not accepting connections ({socketException.SocketErrorCode}) - it only broadcasts while a session is loaded";
        this.LogMessage(LoggingLevel.Warning,
            $"Registration with {this.ConnectionIdentifier} failed: {reason}. Still trying.");
    }

    private void OnNextConnectionStateChange(Connection connection)
    {
        this.isConnected = connection.IsConnected;
        this.LogMessage(LoggingLevel.Information, connection.ToString());
    }

    private void OnNextDispatchedMessage(byte[] message)
    {
        try
        {
            this.udpClient?.Send(message, message.Length);
        }
        catch(Exception exception)
        {
            this.LogMessage(LoggingLevel.Error, exception.Message);
            Debug.WriteLine(exception);
        }
    }

    private void OnNextTrackDataUpdate(TrackDataUpdate trackDataUpdate)
    {
        this.accUdpMessageHandler.RequestEntryList();
    }

    private async Task ProcessNextMessage()
    {
        try
        {
            var udpReceiveResult = await this.udpClient.ReceiveAsync()!;
            this.receivedMessageSubject.OnNext(udpReceiveResult.Buffer);
            await using var stream = new MemoryStream(udpReceiveResult.Buffer);
            using var reader = new BinaryReader(stream);
            this.accUdpMessageHandler.ProcessMessage(reader);
        }
        catch(Exception) when(this.isStopped)
        {
            // Closing the client ends the pending receive with an exception.
        }
        catch(Exception exception)
        {
            this.LogMessage(LoggingLevel.Error, $"Unexpected Error Processing Message: {exception}");
            this.Stop();
        }
    }

    private void Shutdown()
    {
        if(Interlocked.Increment(ref this.shutdownCount) > 1)
        {
            return;
        }

        this.LogMessage(LoggingLevel.Information, "Disconnecting from ACC Broadcasting API...");
        this.accUdpMessageHandler.Disconnect(this.isConnected);
        this.subscriptionSink?.Dispose();
        this.udpClient?.Close();
        this.udpClient?.Dispose();
        this.udpClient = null;
    }

    private void WaitUntilRegistered(CancellationToken cancellationToken)
    {
        this.LogMessage(LoggingLevel.Information, "Waiting for ACC registration...");
        var lastFailureLoggedAtUtc = DateTime.MinValue;
        var isRegistered = false;
        while(!isRegistered)
        {
            if(this.isStopped)
            {
                return;
            }

            cancellationToken.ThrowIfCancellationRequested();
            UdpClient client = null;
            try
            {
                var endPoint = IPEndPoint.Parse(this.ConnectionIdentifier);
                var message = this.accUdpMessageHandler.CreateRegisterCommandApplicationMessage(
                    this.DisplayName,
                    this.ConnectionPassword,
                    this.UpdateInterval,
                    this.CommandPassword);
                client = this.CreateUdpClient(endPoint);
                client.Send(message, message.Length);
                var receiveBytes = client.Receive(ref endPoint);

                using var stream = new MemoryStream(receiveBytes);
                using var reader = new BinaryReader(stream);
                isRegistered = true;
                this.accUdpMessageHandler.ProcessMessage(reader);
                this.udpClient = client;
                return;
            }
            catch(SocketException socketException)
            {
                client?.Close();
                if(DateTime.UtcNow - lastFailureLoggedAtUtc >= RegistrationFailureLogInterval)
                {
                    lastFailureLoggedAtUtc = DateTime.UtcNow;
                    this.LogRegistrationFailure(socketException);
                }
            }

            Task.Delay(TimeSpan.FromSeconds(2), cancellationToken)
                .GetAwaiter()
                .GetResult();
        }
    }
}