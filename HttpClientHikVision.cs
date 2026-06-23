using System.Text.Json;
using ApiLibTest.CSHCSDKDemo;

public class HttpClientHikVision()
{
    public static T? Post<T>(string url, string body) where T : class
    {
        Dictionary<string, string> headers = new Dictionary<string, string>()
        {
            { HttpClientImpl.HTTP_HEADER_ACCEPT, "application/json" },
            { HttpClientImpl.HTTP_HEADER_CONTENT_TYPE, "application/json;charset=UTF-8" },
            { "userId", "#userId#" }
        };
        var result = HttpClientImpl.Post(url, headers, Secrets.Key, Secrets.Secret, body);
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        return JsonSerializer.Deserialize<T>(result, options);
    }
}
