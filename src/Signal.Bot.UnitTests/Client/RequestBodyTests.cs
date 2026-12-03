using System.Reflection;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Signal.Bot.Requests;
using Signal.Bot.Serialization;
using Signal.Bot.UnitTests.Utils;

namespace Signal.Bot.UnitTests.Client;

public class RequestBodyTests
{
    private const string BaseUrl = "http://localhost:8080";

    private static SignalBotClient CreateClient(StubHttpMessageHandler handler)
        => SignalBotClientFactory.CreateForUnitTests(
            new HttpClient(handler) { BaseAddress = new Uri(BaseUrl) });

    private static void AssertJson(string expected, string? actual)
    {
        Assert.NotNull(actual);
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(expected), JsonNode.Parse(actual)), $"Expected {expected} but was {actual}");
    }

    [Fact(Timeout = 5000)]
    public async Task SendMessageAsync_BodyContainsOnlyApiDefinedProperties()
    {
        var handler = StubHttpMessageHandler.Json("""{"timestamp":1700000000000}""", System.Net.HttpStatusCode.Created);
        using var client = CreateClient(handler);

        await client.SendMessageAsync("+1234567890", "Hello", TestContext.Current.CancellationToken);

        var request = Assert.Single(handler.Requests);
        Assert.Multiple(
            () => Assert.Equal(HttpMethod.Post, request.Method),
            () => Assert.Equal($"{BaseUrl}/v2/send", request.Uri),
            () => AssertJson("""{"message":"Hello","number":"+1234567890","recipients":["+1234567890"]}""", request.Body));
    }

    [Fact(Timeout = 5000)]
    public async Task UpdateContactAsync_BodyDoesNotContainPathParameter()
    {
        var handler = StubHttpMessageHandler.Status(System.Net.HttpStatusCode.NoContent);
        using var client = CreateClient(handler);

        await client.SendRequestAsync(
            new UpdateContactRequest("+1234567890") { Name = "Alice", Recipient = "+49170" },
            cancellationToken: TestContext.Current.CancellationToken);

        var request = Assert.Single(handler.Requests);
        Assert.Multiple(
            () => Assert.Equal(HttpMethod.Put, request.Method),
            () => Assert.Equal($"{BaseUrl}/v1/contacts/+1234567890", request.Uri),
            () => AssertJson("""{"name":"Alice","recipient":"+49170"}""", request.Body));
    }

    [Fact(Timeout = 5000)]
    public async Task AddReactionAsync_WritesTimestampAsJsonNumber()
    {
        var handler = StubHttpMessageHandler.Status(System.Net.HttpStatusCode.NoContent);
        using var client = CreateClient(handler);

        await client.AddReactionAsync("x", "+49170", "+49171",
            new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc), TestContext.Current.CancellationToken);

        var request = Assert.Single(handler.Requests);
        AssertJson("""{"reaction":"x","recipient":"+49170","target_author":"+49171","timestamp":1736937000000}""",
            request.Body);
    }

    [Fact(Timeout = 5000)]
    public async Task RemoveReactionRequest_WritesTheCallerSuppliedTimestampAsJsonNumber()
    {
        var handler = StubHttpMessageHandler.Status(System.Net.HttpStatusCode.NoContent);
        using var client = CreateClient(handler);

        await client.SendRequestAsync(
            new RemoveReactionRequest("+1234567890")
            {
                Reaction = "x",
                Recipient = "+49170",
                TargetAuthor = "+49171",
                Timestamp = new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc)
            },
            cancellationToken: TestContext.Current.CancellationToken);

        var request = Assert.Single(handler.Requests);
        Assert.Multiple(
            () => Assert.Equal(HttpMethod.Delete, request.Method),
            () => Assert.Equal($"{BaseUrl}/v1/reactions/+1234567890", request.Uri),
            () => AssertJson("""{"reaction":"x","recipient":"+49170","target_author":"+49171","timestamp":1736937000000}""",
                request.Body));
    }

    [Fact(Timeout = 5000)]
    public async Task VotePollRequest_WritesPollTimestampAsJsonString()
    {
        var handler = StubHttpMessageHandler.Status(System.Net.HttpStatusCode.NoContent);
        using var client = CreateClient(handler);

        await client.SendRequestAsync(
            new VotePollRequest("+1234567890")
            {
                Recipient = "+49170",
                Timestamp = new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc)
            },
            cancellationToken: TestContext.Current.CancellationToken);

        var request = Assert.Single(handler.Requests);
        AssertJson("""{"poll_timestamp":"1736937000000","recipient":"+49170"}""", request.Body);
    }

    [Fact(Timeout = 5000)]
    public async Task UpdateProfileAsync_WithoutAvatar_OmitsAvatar()
    {
        var handler = StubHttpMessageHandler.Status(System.Net.HttpStatusCode.NoContent);
        using var client = CreateClient(handler);

        await client.UpdateProfileAsync("Bot", "About", cancellationToken: TestContext.Current.CancellationToken);

        var request = Assert.Single(handler.Requests);
        AssertJson("""{"name":"Bot","about":"About"}""", request.Body);
    }

    [Fact]
    public void EveryRequestType_SerializesOnlyExplicitlyNamedProperties()
    {
        var requestTypes = typeof(RequestBase).Assembly.GetTypes()
            .Where(t => t is { IsAbstract: false, IsClass: true } && typeof(IRequest).IsAssignableFrom(t))
            .ToList();
        Assert.NotEmpty(requestTypes);

        var leaks = new List<string>();
        foreach (var type in requestTypes)
        {
            foreach (var property in JsonBotAPI.Get(type).Properties.Where(p => p.Get is not null))
            {
                var member = type.GetProperties().FirstOrDefault(p =>
                    p.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name == property.Name);
                if (member is null)
                {
                    leaks.Add($"{type.Name}.{property.Name}");
                }
            }
        }

        Assert.Empty(leaks);
    }
}
