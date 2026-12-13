namespace SimRacingSdk.Ace.SharedMemory.Models;

public record AceSharedMemorySession
{
    private const string FreeRoamTrackConfiguration = "Freeroam";

    private readonly AceStaticData staticData;
    private readonly AceGraphicsData graphicsData;

    public AceSharedMemorySession(AceStaticData staticData, AceGraphicsData graphicsData)
    {
        this.staticData = staticData;
        this.graphicsData = graphicsData;
        this.CarModel = graphicsData.CarModel;
        this.DurationMs = graphicsData.SessionState.TimeLeftMs;
        this.IsFreeRoam = string.Equals(staticData.TrackConfiguration,
            FreeRoamTrackConfiguration,
            StringComparison.OrdinalIgnoreCase);
        this.IsOnline = staticData.IsOnline;
        this.IsRunning = true;
        this.NumberOfCars = graphicsData.TotalDrivers;
        this.SessionId = Guid.NewGuid();
        this.SessionType = staticData.Session.ToString();
        this.TrackConfiguration = staticData.TrackConfiguration;
        this.TrackName = staticData.Track;
    }

    public string CarModel { get; internal set; }
    public float DistanceKm { get; internal set; }
    public float DurationMs { get; }
    public bool IsFreeRoam { get; }
    public bool IsRunning { get; internal set; }
    public uint NumberOfCars { get; }
    public Guid SessionId { get; }
    public string SessionType { get; internal set; }
    public string TrackConfiguration { get; }
    public string TrackName { get; }
    public bool IsOnline { get; set; }
}
