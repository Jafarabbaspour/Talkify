namespace TalkifySite.Application.Options;

public class LiveKitOptions
{
    public const string Section = "LiveKit";
    /// <summary>Address the browser connects to, e.g. ws://localhost:7880.</summary>
    public string Url { get; set; } = "ws://localhost:7880";
    /// <summary>Address this server calls, e.g. http://localhost:7880.</summary>
    public string ApiUrl { get; set; } = "http://localhost:7880";
    public string ApiKey { get; set; } = "";
    public string ApiSecret { get; set; } = "";
}

public class MeetingOptions
{
    public const string Section = "Meetings";
    /// <summary>Limits of a user with no active paid plan.</summary>
    public int FreeCapacity { get; set; } = 5;
    public int FreeMaxMinutes { get; set; } = 40;
    /// <summary>Cameras on at once without a paid plan. Keep it at or below the smallest paid plan.</summary>
    public int FreeMaxCameras { get; set; } = 1;
    /// <summary>Recording storage (MB) of a user with no paid plan. 0 = recording is a paid feature.</summary>
    public int FreeStorageMb { get; set; } = 0;
}

public class RecordingOptions
{
    /// <summary>Folder for recording files. Never inside wwwroot. Set from the content root at startup.</summary>
    public string Root { get; set; } = "";
    /// <summary>Largest chunk the host's browser may send in one request.</summary>
    public int MaxChunkBytes { get; set; } = 8 * 1024 * 1024;
}
