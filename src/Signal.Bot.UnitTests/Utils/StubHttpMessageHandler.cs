using System.Net;

namespace Signal.Bot.UnitTests.Utils;

/// <summary>
/// Fake <see cref="HttpMessageHandler"/> that records every request (including the body) and answers with a canned response or error.
/// </summary>
public sealed class StubHttpMessageHandler(
    Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> responder) : HttpMessageHandler
{
    public List<RecordedRequest> Requests { get; } = [];

    public static StubHttpMessageHandler Json(string json, HttpStatusCode statusCode = HttpStatusCode.OK)
        => new((_, _) => Task.FromResult(new HttpResponseMessage(statusCode) { Content = new StringContent(json) }));

    public static StubHttpMessageHandler Status(HttpStatusCode statusCode)
        => new((_, _) => Task.FromResult(new HttpResponseMessage(statusCode)));

    public static StubHttpMessageHandler Throwing(Exception exception)
        => new((_, _) => Task.FromException<HttpResponseMessage>(exception));

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var body = request.Content is null
            ? null
            : await request.Content.ReadAsStringAsync(cancellationToken);
        Requests.Add(new RecordedRequest(request.Method, request.RequestUri?.AbsoluteUri ?? string.Empty, body));
        return await responder(request, cancellationToken);
    }

    public sealed record RecordedRequest(HttpMethod Method, string Uri, string? Body);
}
