using System.Text.Json;
using ApiLibTest.Contracts;
using ApiLibTestInline;

var baseUrl = "https://192.168.200.1:7443/artemis";

try
{
    var beginTime = new DateTime(2026, 6, 19).ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:sszzz");
    var endTime = new DateTime(2026, 6, 20).ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:sszzz");

    var playbackRequest = new PlaybackUrlsRequest
    {
        BeginTime = beginTime,
        EndTime = endTime,
        CameraIndexCode = "112",
        Protocol = "rtsp"
    };
    var playbackPayload = JsonSerializer.Serialize(playbackRequest);

    var playbackResult = HttpClientHikVision.Post<PlaybackUrlsResponse>(
        baseUrl + "/api/video/v1/cameras/playbackURLs",
        playbackPayload);

    var start = DateTimeOffset.Parse(playbackResult.Data.List[1].BeginTime);
    var end = DateTimeOffset.Parse(playbackResult.Data.List[1].EndTime);

    var startList = Fuzzing.GenerateDateStrings(start).ToArray();
    var endList = Fuzzing.GenerateDateStrings(end).ToArray();

    for (var i = 0; i < startList.Count(); i++)
    {
        var fuzzStart = startList?[i];
        var fuzzEnd = startList?[i];

        var downloadRequest = new DownloadRequest
        {
            Authentication = playbackResult.Data.Authentication,
            Url = playbackResult.Data.Url,
            BeginTime = fuzzStart,
            EndTime = fuzzEnd,
            VideoType = 3
        };

        var downloadPayload = JsonSerializer.Serialize(
            downloadRequest);

        var downloadResult = HttpClientHikVision.Post<DownloadResponse>(
            baseUrl + "/api/video/v1/download",
            downloadPayload);

        Console.WriteLine("try {0}, {1}", fuzzStart, fuzzEnd);

        if (!string.IsNullOrWhiteSpace(downloadResult?.DownloadId))
        {
            Console.WriteLine("success");
            break;
        }
    }

    //var downloadUrlRequest = new DownloadUrlRequest
    //{
    //    DownloadId = downloadResult.DownloadId
    //};
    //var downloadUrlPayload = JsonSerializer.Serialize(downloadUrlRequest);

    //var downloadUrlResult = HttpClientHikVision.Post<DownloadUrlResponse>(
    //    baseUrl + "/api/video/v1/downloadURL",
    //    downloadUrlPayload);
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
    Console.ReadLine();
    throw;
}

Console.WriteLine("end");
Console.ReadKey();
