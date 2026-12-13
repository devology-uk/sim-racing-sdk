using System.Reactive.Linq;
using System.Reactive.Subjects;
using SimRacingSdk.Ace.SharedMemory.Abstractions;
using SimRacingSdk.Ace.SharedMemory.Enums;
using SimRacingSdk.Ace.SharedMemory.Models;
using SimRacingSdk.Core.Enums;
using SimRacingSdk.Core.Messages;
using SimRacingSdk.Core.Services;

namespace SimRacingSdk.Ace.SharedMemory;

public class AceSharedMemoryConnection : IAceSharedMemoryConnection
{
    private readonly Subject<AceAppStatusChange> appStatusChangesSubject = new();
    private readonly Subject<AceFlagState> flagStateSubject = new();
    private readonly LogMessageBroker logMessageBroker = new(nameof(AceSharedMemoryConnection));
    private readonly Subject<AceSharedMemoryLap> newLapSubject = new();
    private readonly Subject<AceSharedMemorySession> sessionEndedSubject = new();
    private readonly Subject<AceSharedMemorySession> sessionStartedSubject = new();
    private readonly IAceSharedMemoryProvider sharedMemoryProvider;
    private readonly Subject<AceTelemetryFrame> telemetrySubject = new();

    private const float Sector1Boundary = 1f / 3f;
    private const float Sector2Boundary = 2f / 3f;
    private const int RestartTimeJumpMs = 60000;

    private AceSharedMemorySession? currentSession;
    private AceFlagState? lastFlagState;
    private AceGraphicsData? lastGraphicsData;
    private AceGraphicsData? lastLiveGraphicsData;
    private AceStaticData? lastStaticData;
    private readonly HashSet<string> observedSessionPhaseNames = new();
    private bool hasSessionStartedThisUpdate;
    private int? sector1TimeMs;
    private int? sector2TimeMs;
    private IDisposable? updateSubscription;

    public AceSharedMemoryConnection(IAceSharedMemoryProvider sharedMemoryProvider)
    {
        this.sharedMemoryProvider = sharedMemoryProvider;
    }

    public IObservable<AceAppStatusChange> AppStatusChanges => this.appStatusChangesSubject.AsObservable();
    public IObservable<AceFlagState> FlagState => this.flagStateSubject.AsObservable();
    public IObservable<AceSharedMemoryLap> Laps => this.newLapSubject.AsObservable();
    public IObservable<LogMessage> LogMessages => this.logMessageBroker.Messages;
    public IObservable<AceSharedMemorySession> SessionEnded => this.sessionEndedSubject.AsObservable();
    public IObservable<AceSharedMemorySession> SessionStarted => this.sessionStartedSubject.AsObservable();
    public IObservable<AceTelemetryFrame> Telemetry => this.telemetrySubject.AsObservable();

    public void Dispose()
    {
        this.Dispose(true);
        GC.SuppressFinalize(this);
    }

    public void Start(double updateIntervalMs = 50)
    {
        this.updateSubscription = Observable.Interval(TimeSpan.FromMilliseconds(updateIntervalMs))
                                            .Subscribe(this.OnNextUpdate);
    }

    public void Stop()
    {
        this.EndCurrentSession();
        this.updateSubscription?.Dispose();
        this.updateSubscription = null;
    }

    protected virtual void Dispose(bool disposing)
    {
        if(!disposing)
        {
            return;
        }

        this.Stop();
    }

    private void BeginNewSession(AceGraphicsData graphicsData, AceStaticData staticData)
    {
        this.EndCurrentSession();

        this.sector1TimeMs = null;
        this.sector2TimeMs = null;
        this.observedSessionPhaseNames.Clear();

        this.currentSession = new AceSharedMemorySession(staticData, graphicsData);
        this.hasSessionStartedThisUpdate = true;
        this.sessionStartedSubject.OnNext(this.currentSession);
    }

    private void EndCurrentSession()
    {
        if(this.currentSession == null)
        {
            return;
        }

        this.currentSession.SessionType = AceSessionTypeResolver.Resolve(this.currentSession.SessionType,
            this.observedSessionPhaseNames);
        this.currentSession.IsRunning = false;
        this.sessionEndedSubject.OnNext(this.currentSession);
        this.currentSession = null;
    }

    private void LogGraphicsData(AceGraphicsData graphicsData)
    {
        this.LogMessage(LoggingLevel.Debug, graphicsData.ToString());
    }

    private void LogMessage(LoggingLevel loggingLevel, string content)
    {
        this.logMessageBroker.Log(loggingLevel, content);
    }

    private void LogStaticData(AceStaticData staticData)
    {
        if(this.lastStaticData == null || !this.lastStaticData.IsSameSession(staticData))
        {
            this.LogMessage(LoggingLevel.Information, staticData.ToString());
        }
    }

    private void OnNextUpdate(long index)
    {
        var staticData = this.sharedMemoryProvider.ReadStaticData();
        this.LogStaticData(staticData);

        var graphicsData = this.sharedMemoryProvider.ReadGraphicsData();
        this.LogGraphicsData(graphicsData);

        if(this.lastStaticData == null)
        {
            this.lastStaticData = staticData;
            this.lastGraphicsData = graphicsData;
            return;
        }

        this.hasSessionStartedThisUpdate = false;
        this.TrackSessionPhase(graphicsData);
        this.UpdateSession(graphicsData, staticData);
        this.UpdateSessionProgress(graphicsData);
        this.UpdateFlagState(graphicsData);
        this.UpdateSectorSplits(graphicsData);
        this.UpdateActiveLap(graphicsData, staticData);

        this.lastStaticData = staticData;
        this.lastGraphicsData = graphicsData;

        if(this.currentSession == null)
        {
            return;
        }

        var physicsData = this.sharedMemoryProvider.ReadPhysicsData();
        if(physicsData.IsEmpty)
        {
            return;
        }

        this.LogMessage(LoggingLevel.Debug, physicsData.ToString());
        this.telemetrySubject.OnNext(new AceTelemetryFrame(staticData, graphicsData, physicsData));
    }

    private void TrackSessionPhase(AceGraphicsData graphicsData)
    {
        if(this.currentSession == null || string.IsNullOrEmpty(graphicsData.SessionState.PhaseName))
        {
            return;
        }

        this.observedSessionPhaseNames.Add(graphicsData.SessionState.PhaseName);
    }

    // Loading a car starts a session while shared memory still holds the previous car's lap count and last lap,
    // so a lap count rise on that same update is stale, not a lap (rig run 2026-10-23: every car change produced
    // one, carrying the last car's lap time under the new car's name).
    private void UpdateActiveLap(AceGraphicsData graphicsData, AceStaticData staticData)
    {
        if(this.lastGraphicsData == null || this.hasSessionStartedThisUpdate
                                          || graphicsData.TotalLapCount <= this.lastGraphicsData.TotalLapCount)
        {
            return;
        }

        var aceSharedMemoryLap = new AceSharedMemoryLap(staticData,
            graphicsData,
            this.sector1TimeMs,
            this.sector2TimeMs);
        this.newLapSubject.OnNext(aceSharedMemoryLap);
        this.LogMessage(LoggingLevel.Information, aceSharedMemoryLap.ToString());

        this.sector1TimeMs = null;
        this.sector2TimeMs = null;
    }

    private void UpdateFlagState(AceGraphicsData graphicsData)
    {
        if(this.currentSession == null)
        {
            return;
        }

        var flagState = new AceFlagState(graphicsData.Flag, graphicsData.GlobalFlag);

        if(this.lastFlagState != null && flagState == this.lastFlagState)
        {
            return;
        }

        this.lastFlagState = flagState;
        this.flagStateSubject.OnNext(flagState);
    }

    private void UpdateSectorSplits(AceGraphicsData graphicsData)
    {
        if(this.lastGraphicsData == null)
        {
            return;
        }

        var lastPosition = this.lastGraphicsData.NormalizedPosition;
        var currentPosition = graphicsData.NormalizedPosition;

        if(this.sector1TimeMs == null && lastPosition < Sector1Boundary && currentPosition >= Sector1Boundary)
        {
            this.sector1TimeMs = graphicsData.CurrentLapTimeMs;
        }

        if(this.sector2TimeMs == null && lastPosition < Sector2Boundary && currentPosition >= Sector2Boundary)
        {
            this.sector2TimeMs = graphicsData.CurrentLapTimeMs;
        }
    }

    private void UpdateSession(AceGraphicsData graphicsData, AceStaticData staticData)
    {
        if(this.lastStaticData!.IsSameSession(staticData))
        {
            this.UpdateSameSession(graphicsData, staticData);
            return;
        }

        switch(graphicsData.Status)
        {
            case AceStatus.Live:
                this.BeginNewSession(graphicsData, staticData);
                break;
            case AceStatus.Off:
                this.EndCurrentSession();
                break;
        }

        if(this.lastGraphicsData != null && this.lastGraphicsData.Status != graphicsData.Status)
        {
            this.appStatusChangesSubject.OnNext(new AceAppStatusChange(this.lastGraphicsData.Status,
                graphicsData.Status));
        }

        this.lastLiveGraphicsData = graphicsData.Status == AceStatus.Live ? graphicsData : null;
    }

    // CurrentKm drops back to 0 when the game leaves the session, so the furthest reading is the distance driven.
    private void UpdateSessionProgress(AceGraphicsData graphicsData)
    {
        if(this.currentSession == null || graphicsData.Status != AceStatus.Live)
        {
            return;
        }

        if(!string.IsNullOrEmpty(graphicsData.CarModel))
        {
            this.currentSession.CarModel = graphicsData.CarModel;
        }

        this.currentSession.DistanceKm = Math.Max(this.currentSession.DistanceKm, graphicsData.CurrentKm);
    }

    private void UpdateSameSession(AceGraphicsData graphicsData, AceStaticData staticData)
    {
        if(graphicsData.Status != AceStatus.Live)
        {
            return;
        }

        if(this.currentSession == null || this.IsSessionRestart(graphicsData))
        {
            this.BeginNewSession(graphicsData, staticData);
        }

        this.lastLiveGraphicsData = graphicsData;
    }

    private bool IsSessionRestart(AceGraphicsData graphicsData)
    {
        if(this.lastLiveGraphicsData == null || AceSessionTypeResolver.IsInRaceFinishSequence(this.observedSessionPhaseNames))
        {
            return false;
        }

        var hasClockJumpedBack = graphicsData.SessionState.TimeLeftMs > this.lastLiveGraphicsData.SessionState.TimeLeftMs + RestartTimeJumpMs;
        var hasLapCountReset = graphicsData.TotalLapCount < this.lastLiveGraphicsData.TotalLapCount;
        return hasClockJumpedBack || hasLapCountReset;
    }
}
