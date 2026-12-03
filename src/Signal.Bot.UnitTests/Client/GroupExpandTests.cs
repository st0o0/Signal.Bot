using Signal.Bot.Types;
using Signal.Bot.UnitTests.Utils;

namespace Signal.Bot.UnitTests.Client;

public class GroupExpandTests
{
    private const string BaseUrl = "http://localhost:8080";

    // Shape of ExpandedGroupEntry in bbernhard/signal-cli-rest-api src/client/client.go (members are objects, uuid-only members have an empty number).
    private const string ExpandedGroupJson = """
        {
          "name": "Project Team",
          "description": "Our awesome project team",
          "id": "group.abc=",
          "internal_id": "abc=",
          "members": [
            {"number": "+491701111111", "uuid": "11111111-1111-1111-1111-111111111111"},
            {"number": "", "uuid": "22222222-2222-2222-2222-222222222222"}
          ],
          "blocked": false,
          "member": true,
          "pending_invites": [
            {"number": "+491703333333", "uuid": "33333333-3333-3333-3333-333333333333"}
          ],
          "pending_requests": [],
          "invite_link": "https://signal.group/#abc",
          "admins": [
            {"number": "+491701111111", "uuid": "11111111-1111-1111-1111-111111111111"}
          ],
          "permissions": {"add_members": "only-admins", "edit_group": "every-member", "send_messages": "every-member"}
        }
        """;

    private static SignalBotClient CreateClient(StubHttpMessageHandler handler)
        => SignalBotClientFactory.CreateForUnitTests(
            new HttpClient(handler) { BaseAddress = new Uri(BaseUrl) });

    private static void AssertExpandedGroup(ExpandedGroup group) => Assert.Multiple(
        () => Assert.Equal("group.abc=", group.Id),
        () => Assert.Equal("abc=", group.InternalId),
        () => Assert.Equal("Project Team", group.Name),
        () => Assert.Equal("Our awesome project team", group.Description),
        () => Assert.Equal(false, group.Blocked),
        () => Assert.Equal(true, group.IsMember),
        () => Assert.Equal("https://signal.group/#abc", group.InviteLink),
        () => Assert.Equal(
            [
                new GroupMember { Number = "+491701111111", Uuid = "11111111-1111-1111-1111-111111111111" },
                new GroupMember { Number = "", Uuid = "22222222-2222-2222-2222-222222222222" }
            ],
            group.Members),
        () => Assert.Equal(
            [new GroupMember { Number = "+491703333333", Uuid = "33333333-3333-3333-3333-333333333333" }],
            group.PendingInvites),
        () => Assert.Empty(group.PendingRequests!),
        () => Assert.Equal(
            [new GroupMember { Number = "+491701111111", Uuid = "11111111-1111-1111-1111-111111111111" }],
            group.Admins),
        () => Assert.Equal(
            new GroupPermissions { AddMembers = "only-admins", EditGroup = "every-member", SendMessages = "every-member" },
            group.Permissions));

    [Fact(Timeout = 5000)]
    public async Task GetGroupsExpandedAsync_SendsExpandTrueAndDeserializesMemberObjects()
    {
        var handler = StubHttpMessageHandler.Json($"[{ExpandedGroupJson}]");
        using var client = CreateClient(handler);

        var groups = await client.GetGroupsExpandedAsync(TestContext.Current.CancellationToken);

        var request = Assert.Single(handler.Requests);
        Assert.Multiple(
            () => Assert.Equal(HttpMethod.Get, request.Method),
            () => Assert.Equal($"{BaseUrl}/v1/groups/+1234567890?expand=true", request.Uri),
            () => Assert.Null(request.Body),
            () => AssertExpandedGroup(Assert.Single(groups)));
    }

    [Fact(Timeout = 5000)]
    public async Task GetGroupExpandedAsync_SendsExpandTrueAndDeserializesMemberObjects()
    {
        var handler = StubHttpMessageHandler.Json(ExpandedGroupJson);
        using var client = CreateClient(handler);

        var group = await client.GetGroupExpandedAsync("group.abc=", TestContext.Current.CancellationToken);

        var request = Assert.Single(handler.Requests);
        Assert.Multiple(
            () => Assert.Equal(HttpMethod.Get, request.Method),
            () => Assert.Equal($"{BaseUrl}/v1/groups/+1234567890/group.abc=?expand=true", request.Uri),
            () => Assert.Null(request.Body),
            () => AssertExpandedGroup(group));
    }

    [Fact(Timeout = 5000)]
    public async Task GetGroupsAsync_StaysUnexpandedAndSendsNoQuery()
    {
        var handler = StubHttpMessageHandler.Json("""[{"id":"group.abc=","members":["+491701111111"]}]""");
        using var client = CreateClient(handler);

        var groups = await client.GetGroupsAsync(TestContext.Current.CancellationToken);

        Assert.Multiple(
            () => Assert.Equal($"{BaseUrl}/v1/groups/+1234567890", Assert.Single(handler.Requests).Uri),
            () => Assert.Equal(["+491701111111"], Assert.Single(groups).Members));
    }

    [Fact(Timeout = 5000)]
    public async Task BlockGroupAsync_WithBaseAddressPathPrefix_KeepsThePrefix()
    {
        var handler = StubHttpMessageHandler.Status(System.Net.HttpStatusCode.NoContent);
        using var client = SignalBotClientFactory.CreateForUnitTests(
            new HttpClient(handler) { BaseAddress = new Uri($"{BaseUrl}/signal/") });

        await client.BlockGroupAsync("group-1", TestContext.Current.CancellationToken);

        Assert.Equal($"{BaseUrl}/signal/v1/groups/+1234567890/group-1/block", Assert.Single(handler.Requests).Uri);
    }
}
