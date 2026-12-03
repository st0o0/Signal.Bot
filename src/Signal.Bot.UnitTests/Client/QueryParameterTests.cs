using System.Net;
using System.Text.Json.Nodes;
using Signal.Bot.Requests;
using Signal.Bot.UnitTests.Utils;

namespace Signal.Bot.UnitTests.Client;

public class QueryParameterTests
{
    private const string BaseUrl = "http://localhost:8080";

    private static void AssertJson(string expected, string? actual)
    {
        Assert.NotNull(actual);
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(expected), JsonNode.Parse(actual)),
            $"Expected {expected} but was {actual}");
    }

    private static SignalBotClient CreateClient(StubHttpMessageHandler handler)
        => SignalBotClientFactory.CreateForUnitTests(
            new HttpClient(handler) { BaseAddress = new Uri(BaseUrl) });

    [Fact(Timeout = 5000)]
    public async Task GetQrCodeLinkAsync_SendsDeviceNameAndVersionAsQueryAndNoBody()
    {
        var handler = new StubHttpMessageHandler((_, _) => Task.FromResult(
            new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent([0x89, 0x50, 0x4E, 0x47]) }));
        using var client = CreateClient(handler);

        var png = await client.GetQrCodeLinkAsync("my device+1", 12, TestContext.Current.CancellationToken);

        var request = Assert.Single(handler.Requests);
        Assert.Multiple(
            () => Assert.Equal(new byte[] { 0x89, 0x50, 0x4E, 0x47 }, png),
            () => Assert.Equal(HttpMethod.Get, request.Method),
            () => Assert.Equal($"{BaseUrl}/v1/qrcodelink?device_name=my%20device%2B1&qrcode_version=12", request.Uri),
            () => Assert.Null(request.Body));
    }

    [Fact(Timeout = 5000)]
    public async Task GetQrCodeLinkAsync_WithDefaultVersion_SendsVersion10()
    {
        var handler = StubHttpMessageHandler.Json("png");
        using var client = CreateClient(handler);

        _ = await client.GetQrCodeLinkAsync("bot", cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal($"{BaseUrl}/v1/qrcodelink?device_name=bot&qrcode_version=10", Assert.Single(handler.Requests).Uri);
    }

    [Fact(Timeout = 5000)]
    public async Task GetRawDeviceLinkAsync_SendsDeviceNameAsQueryAndNoBody()
    {
        var handler = StubHttpMessageHandler.Json("""{"device_link_uri":"sgnl://linkdevice?uuid=1"}""");
        using var client = CreateClient(handler);

        var result = await client.GetRawDeviceLinkAsync("a&b", TestContext.Current.CancellationToken);

        var request = Assert.Single(handler.Requests);
        Assert.Multiple(
            () => Assert.Equal("sgnl://linkdevice?uuid=1", result.DeviceLinkUri),
            () => Assert.Equal(HttpMethod.Get, request.Method),
            () => Assert.Equal($"{BaseUrl}/v1/qrcodelink/raw?device_name=a%26b", request.Uri),
            () => Assert.Null(request.Body));
    }

    [Fact(Timeout = 5000)]
    public async Task SearchNumbersAsync_SendsEveryNumberAsEncodedNumbersParameter()
    {
        var handler = StubHttpMessageHandler.Json(
            """[{"number":"+49170","registered":true},{"number":"+49171","registered":false}]""");
        using var client = CreateClient(handler);

        var result = await client.SearchNumbersAsync(["+49170", "+49171"], TestContext.Current.CancellationToken);

        var request = Assert.Single(handler.Requests);
        Assert.Multiple(
            () => Assert.Equal(2, result.Count),
            () => Assert.Equal(HttpMethod.Get, request.Method),
            () => Assert.Equal($"{BaseUrl}/v1/search/+1234567890?numbers=%2B49170&numbers=%2B49171", request.Uri),
            () => Assert.Null(request.Body));
    }

    [Theory(Timeout = 5000)]
    [InlineData(null, "")]
    [InlineData(true, "?all_recipients=true")]
    [InlineData(false, "?all_recipients=false")]
    public async Task GetContactsRequest_AllRecipients_IsFormattedAsLowercaseBooleanOrOmitted(
        bool? allRecipients, string expectedQuery)
    {
        var handler = StubHttpMessageHandler.Json("[]");
        using var client = CreateClient(handler);

        var contacts = await client.SendRequestAsync(
            new GetContactsRequest("+1234567890") { AllRecipients = allRecipients },
            cancellationToken: TestContext.Current.CancellationToken);

        var request = Assert.Single(handler.Requests);
        Assert.Multiple(
            () => Assert.Empty(contacts),
            () => Assert.Equal($"{BaseUrl}/v1/contacts/+1234567890{expectedQuery}", request.Uri),
            () => Assert.Null(request.Body));
    }

    [Fact(Timeout = 5000)]
    public async Task GetContactRequest_AllRecipients_IsSentAsQuery()
    {
        var handler = StubHttpMessageHandler.Json("""{"number":"+49170"}""");
        using var client = CreateClient(handler);

        _ = await client.SendRequestAsync(
            new GetContactRequest("+1234567890", "uuid-1") { AllRecipients = true },
            cancellationToken: TestContext.Current.CancellationToken);

        var request = Assert.Single(handler.Requests);
        Assert.Multiple(
            () => Assert.Equal($"{BaseUrl}/v1/contacts/+1234567890/uuid-1?all_recipients=true", request.Uri),
            () => Assert.Null(request.Body));
    }

    [Fact(Timeout = 5000)]
    public async Task GetReceivedMessagesRequest_SendsEverySetParameterAndOmitsTheOthers()
    {
        var handler = StubHttpMessageHandler.Json("""[{"account":"+1234567890"}]""");
        using var client = CreateClient(handler);

        var messages = await client.SendRequestAsync(
            new GetReceivedMessagesRequest("+1234567890")
            {
                Timeout = 5,
                IgnoreAttachments = true,
                IgnoreStories = false,
                IgnoreAvatars = true,
                IgnoreStickers = false,
                MaxMessages = 20,
                SendReadReceipts = true
            },
            cancellationToken: TestContext.Current.CancellationToken);

        var request = Assert.Single(handler.Requests);
        Assert.Multiple(
            () => Assert.Equal("+1234567890", Assert.Single(messages).Account),
            () => Assert.Equal(HttpMethod.Get, request.Method),
            () => Assert.Equal(
                $"{BaseUrl}/v1/receive/+1234567890?timeout=5&ignore_attachments=true&ignore_stories=false"
                + "&ignore_avatars=true&ignore_stickers=false&max_messages=20&send_read_receipts=true",
                request.Uri),
            () => Assert.Null(request.Body));
    }

    [Fact(Timeout = 5000)]
    public async Task GetReceivedMessagesRequest_WithoutParameters_HasNoQueryString()
    {
        var handler = StubHttpMessageHandler.Json("[]");
        using var client = CreateClient(handler);

        _ = await client.SendRequestAsync(
            new GetReceivedMessagesRequest("+1234567890"),
            cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal($"{BaseUrl}/v1/receive/+1234567890", Assert.Single(handler.Requests).Uri);
    }

    [Fact(Timeout = 5000)]
    public async Task SendRequestAsync_WithCallerRegistry_AppendsItsParametersToTheRequestParameters()
    {
        var handler = StubHttpMessageHandler.Json("[]");
        using var client = CreateClient(handler);
        var extra = new QueryParameterRegistry();
        extra.Add("expand", true);

        _ = await client.SendRequestAsync(
            new GetContactsRequest("+1234567890") { AllRecipients = true },
            extra,
            TestContext.Current.CancellationToken);

        Assert.Equal($"{BaseUrl}/v1/contacts/+1234567890?all_recipients=true&expand=true",
            Assert.Single(handler.Requests).Uri);
    }

    [Fact(Timeout = 5000)]
    public async Task SendRequestAsync_WithCallerRegistryOnly_UsesItAsTheQueryString()
    {
        var handler = StubHttpMessageHandler.Json("[]");
        using var client = CreateClient(handler);
        var extra = new QueryParameterRegistry();
        extra.Add("expand", true);

        _ = await client.SendRequestAsync(new GetGroupsRequest("+1234567890"), extra,
            TestContext.Current.CancellationToken);

        Assert.Equal($"{BaseUrl}/v1/groups/+1234567890?expand=true", Assert.Single(handler.Requests).Uri);
    }

    [Fact(Timeout = 5000)]
    public async Task SendAsync_WithEmptyCallerRegistry_AddsNoQueryString()
    {
        var handler = StubHttpMessageHandler.Json("[]");
        using var client = CreateClient(handler);

        using var response = await client.SendAsync(new GetGroupsRequest("+1234567890"), new QueryParameterRegistry(),
            TestContext.Current.CancellationToken);

        Assert.Equal($"{BaseUrl}/v1/groups/+1234567890", Assert.Single(handler.Requests).Uri);
    }

    [Fact(Timeout = 5000)]
    public async Task BodyRequests_StillSendTheirBodyAndNoQueryString()
    {
        var handler = StubHttpMessageHandler.Status(HttpStatusCode.NoContent);
        using var client = CreateClient(handler);

        await client.RemoveGroupMemberAsync("group-1", ["+49170", "+49171"], TestContext.Current.CancellationToken);

        var request = Assert.Single(handler.Requests);
        Assert.Multiple(
            () => Assert.Equal(HttpMethod.Delete, request.Method),
            () => Assert.Equal($"{BaseUrl}/v1/groups/+1234567890/group-1/members", request.Uri),
            () => AssertJson("""{"members":["+49170","+49171"]}""", request.Body));
    }

    [Fact(Timeout = 5000)]
    public async Task DeleteRequestsWithoutBodyProperties_SendNoBody()
    {
        var handler = StubHttpMessageHandler.Status(HttpStatusCode.NoContent);
        using var client = CreateClient(handler);

        await client.RemoveDeviceAsync(3, TestContext.Current.CancellationToken);
        await client.RemovePinAsync(TestContext.Current.CancellationToken);
        await client.RemoveAttachmentAsync("attachment-1", TestContext.Current.CancellationToken);

        Assert.Multiple(
            () => Assert.Equal(3, handler.Requests.Count),
            () => Assert.All(handler.Requests, request => Assert.Null(request.Body)),
            () => Assert.All(handler.Requests, request => Assert.Equal(HttpMethod.Delete, request.Method)));
    }

    [Fact(Timeout = 5000)]
    public async Task PostRequestsWithoutBodyProperties_SendNoBody()
    {
        var handler = StubHttpMessageHandler.Status(HttpStatusCode.NoContent);
        using var client = CreateClient(handler);

        await client.SyncContactsAsync(TestContext.Current.CancellationToken);
        await client.BlockGroupAsync("group-1", TestContext.Current.CancellationToken);

        Assert.Multiple(
            () => Assert.Equal($"{BaseUrl}/v1/contacts/+1234567890/sync", handler.Requests[0].Uri),
            () => Assert.Equal($"{BaseUrl}/v1/groups/+1234567890/group-1/block", handler.Requests[1].Uri),
            () => Assert.All(handler.Requests, request => Assert.Null(request.Body)));
    }

    [Fact(Timeout = 5000)]
    public async Task RemoveReactionAsync_On204_CompletesAndSendsDeleteWithBody()
    {
        var handler = StubHttpMessageHandler.Status(HttpStatusCode.NoContent);
        using var client = CreateClient(handler);

        await client.RemoveReactionAsync("x", "+49170", "+49171",
            new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc), TestContext.Current.CancellationToken);

        var request = Assert.Single(handler.Requests);
        Assert.Multiple(
            () => Assert.Equal(HttpMethod.Delete, request.Method),
            () => Assert.Equal($"{BaseUrl}/v1/reactions/+1234567890", request.Uri),
            () => AssertJson(
                """{"reaction":"x","recipient":"+49170","target_author":"+49171","timestamp":1736937000000}""",
                request.Body));
    }

    [Fact(Timeout = 5000)]
    public async Task VerifyNumberAsync_On201WithoutBody_Completes()
    {
        var handler = StubHttpMessageHandler.Status(HttpStatusCode.Created);
        using var client = CreateClient(handler);

        await client.VerifyNumberAsync("123456", "1234", TestContext.Current.CancellationToken);

        var request = Assert.Single(handler.Requests);
        Assert.Multiple(
            () => Assert.Equal(HttpMethod.Post, request.Method),
            () => Assert.Equal($"{BaseUrl}/v1/register/+1234567890/verify/123456", request.Uri),
            () => AssertJson("""{"pin":"1234"}""", request.Body));
    }

    [Fact(Timeout = 5000)]
    public async Task RemoveGroupAsync_On200WithoutBody_Completes()
    {
        var handler = StubHttpMessageHandler.Status(HttpStatusCode.OK);
        using var client = CreateClient(handler);

        await client.RemoveGroupAsync("group-1", TestContext.Current.CancellationToken);

        var request = Assert.Single(handler.Requests);
        Assert.Multiple(
            () => Assert.Equal(HttpMethod.Delete, request.Method),
            () => Assert.Equal($"{BaseUrl}/v1/groups/+1234567890/group-1", request.Uri),
            () => Assert.Null(request.Body));
    }

    [Fact]
    public void RemoveUsernameRequest_IsANonGenericRequest()
    {
        var request = new RemoveUsernameRequest("+1234567890");

        Assert.Multiple(
            () => Assert.False(typeof(IRequest<object>).IsAssignableFrom(typeof(RemoveUsernameRequest))),
            () => Assert.Equal(typeof(RequestBase), typeof(RemoveUsernameRequest).BaseType),
            () => Assert.Equal(HttpMethod.Delete, request.HttpMethod),
            () => Assert.Null(request.ToHttpContent()));
    }
}
