#nullable disable

using SimRacingSdk.Acc.Core.Enums;

namespace SimRacingSdk.Acc.Udp.Messages;

public record RealtimeUpdate
{
    [Obsolete("Use RemainingTime.")]
    public TimeSpan ActualRemainingTime => this.RemainingTime;
    public string ActiveCamera { get; internal set; }
    public string ActiveCameraSet { get; internal set; }
    public byte AmbientTemp { get; internal set; }
    public ushort BestLapCarIndex { get; internal set; }
    public ushort BestLapDriverIndex { get; internal set; }
    public LapInfo BestSessionLap { get; internal set; }
    public float Clouds { get; internal set; }
    public string CurrentHudPage { get; internal set; }
    public int EventIndex { get; internal set; }
    public int FocusedCarIndex { get; internal set; }
    public bool IsReplayPlaying { get; internal set; }
    public SessionPhase Phase { get; internal set; }
    public float RainLevel { get; internal set; }

    /// <summary>The time left in the session, or zero when it has no time limit.</summary>
    public TimeSpan RemainingTime => this.HasTimeLimit? this.SessionEndTime: TimeSpan.Zero;
    public float ReplayRemainingTime { get; internal set; }
    public float ReplaySessionTime { get; internal set; }

    /// <summary>
    ///     Despite ACC's name for it, this counts down: it is the time left, and negative when the session has no time
    ///     limit. Subtracting SessionTime from it, as Kunos's sample does, gives a clock that runs at double speed.
    /// </summary>
    public TimeSpan SessionEndTime { get; internal set; }
    public int SessionIndex { get; internal set; }

    /// <summary>The full length of the session, or zero when it has no time limit.</summary>
    public TimeSpan SessionLength =>
        this.HasTimeLimit? this.SessionEndTime + this.SessionTime: TimeSpan.Zero;

    [Obsolete("Use RemainingTime.")]
    public TimeSpan SessionRemainingTime => this.RemainingTime;
    public TimeSpan SessionTime { get; internal set; }
    public RaceSessionType SessionType { get; internal set; }
    public TimeSpan TimeOfDay { get; internal set; }
    public byte TrackTemp { get; internal set; }
    public float Wetness { get; internal set; }

    private bool HasTimeLimit => this.SessionEndTime >= TimeSpan.Zero;
}