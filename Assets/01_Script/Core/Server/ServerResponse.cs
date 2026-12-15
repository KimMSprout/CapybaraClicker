using UnityEngine;

public class ServerResponse
{
    public long StatusCode { get; }
    public string Body { get; }

    public bool IsSuccess => StatusCode >= 200 && StatusCode < 300;

    public ServerResponse(long statusCode, string body)
    {
        StatusCode = statusCode;
        Body = body;
    }
}
