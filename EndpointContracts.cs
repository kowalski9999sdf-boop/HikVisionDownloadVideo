using System.Text.Json.Serialization;

namespace ApiLibTest.Contracts;

public sealed class PlaybackUrlsRequest
{
    [JsonPropertyName("beginTime")]
    public string BeginTime { get; init; } = "";

    [JsonPropertyName("endTime")]
    public string EndTime { get; init; } = "";

    [JsonPropertyName("cameraIndexCode")]
    public string CameraIndexCode { get; init; } = "";

    [JsonPropertyName("protocol")]
    public string Protocol { get; init; } = "";
}

public sealed class PlaybackUrlsResponse
{
    [JsonPropertyName("code")]
    public string Code { get; init; } = "";

    [JsonPropertyName("msg")]
    public string Msg { get; init; } = "";

    [JsonPropertyName("data")]
    public PlaybackUrlsData Data { get; init; } = new();
}

public sealed class PlaybackUrlsData
{
    [JsonPropertyName("uuid")]
    public string Uuid { get; init; } = "";

    [JsonPropertyName("url")]
    public string Url { get; init; } = "";

    [JsonPropertyName("authentication")]
    public string Authentication { get; init; } = "";

    [JsonPropertyName("recordLocation")]
    public int RecordLocation { get; init; }

    [JsonPropertyName("list")]
    public List<PlaybackRecording> List { get; init; } = [];
}

public sealed class PlaybackRecording
{
    [JsonPropertyName("beginTime")]
    public string BeginTime { get; init; } = "";

    [JsonPropertyName("endTime")]
    public string EndTime { get; init; } = "";

    [JsonPropertyName("size")]
    public long Size { get; init; }

    [JsonPropertyName("url")]
    public string Url { get; init; } = "";

    [JsonPropertyName("authentication")]
    public string Authentication { get; init; } = "";
}

public sealed class DownloadRequest
{
    [JsonPropertyName("url")]
    public string Url { get; init; } = "";

    [JsonPropertyName("authentication")]
    public string Authentication { get; init; } = "";

    [JsonPropertyName("beginTime")]
    public string BeginTime { get; init; } = "";

    [JsonPropertyName("endTime")]
    public string EndTime { get; init; } = "";

    [JsonPropertyName("videoType")]
    public int VideoType { get; init; }
}

public sealed class DownloadResponse
{
    [JsonPropertyName("downloadID")]
    public string DownloadId { get; init; } = "";
}

public sealed class DownloadUrlRequest
{
    [JsonPropertyName("downloadID")]
    public string DownloadId { get; init; } = "";
}

public sealed class DownloadUrlResponse
{
    [JsonPropertyName("url")]
    public string Url { get; init; } = "";

    [JsonPropertyName("percent")]
    public string Percent { get; init; } = "";
}
