using NSubstitute;
using Signal.Bot.UnitTests.Utils;

namespace Signal.Bot.UnitTests.Extensions;

public class GroupTests : BotTestBase
{
    [Fact(Timeout = 5000)]
    public async Task GetGroupsAsync_CallsHttpClient()
    {
        SetupJsonResponse("[]");

        _ = await _client.GetGroupsAsync(cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task CreateGroupAsync_CallsHttpClient()
    {
        SetupJsonResponse();

        _ = await _client.CreateGroupAsync(_ => { }, cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task GetGroupAsync_CallsHttpClient()
    {
        SetupJsonResponse();

        _ = await _client.GetGroupAsync("group-id", cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task UpdateGroupAsync_CallsHttpClient()
    {
        SetupResponse();

        await _client.UpdateGroupAsync("group-id", _ => { }, cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task RemoveGroupAsync_CallsHttpClient()
    {
        SetupResponse();

        await _client.RemoveGroupAsync("group-id", cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task AddGroupAdminAsync_CallsHttpClient()
    {
        SetupResponse();

        await _client.AddGroupAdminAsync("group-id", ["+100"], cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task RemoveGroupAdminAsync_CallsHttpClient()
    {
        SetupResponse();

        await _client.RemoveGroupAdminAsync("group-id", ["+100"], cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task BlockGroupAsync_CallsHttpClient()
    {
        SetupResponse();

        await _client.BlockGroupAsync("group-id", cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task JoinGroupAsync_CallsHttpClient()
    {
        SetupResponse();

        await _client.JoinGroupAsync("group-id", cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task AddGroupMemberAsync_CallsHttpClient()
    {
        SetupResponse();

        await _client.AddGroupMemberAsync("group-id", ["+100"], cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task RemoveGroupMemberAsync_CallsHttpClient()
    {
        SetupResponse();

        await _client.RemoveGroupMemberAsync("group-id", ["+100"], cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact(Timeout = 5000)]
    public async Task QuitGroupAsync_CallsHttpClient()
    {
        SetupResponse();

        await _client.QuitGroupAsync("group-id", cancellationToken: TestContext.Current.CancellationToken);

        await _httpClientMock.Received(1).SendAsync(Arg.Any<HttpRequestMessage>(), Arg.Any<CancellationToken>());
    }
}

