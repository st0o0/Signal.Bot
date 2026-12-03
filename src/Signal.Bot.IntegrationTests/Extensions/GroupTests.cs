using System.Net;
using Signal.Bot.IntegrationTests.Utils;
using WireMock.Matchers;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Signal.Bot.IntegrationTests.Extensions;

public class GroupTests : IntegrationTestBase
{
    private const string GroupId = "group.ckRzaEd4VmRzNnJaASAEsasa";

    [Fact(Timeout = 15000)]
    public async Task CreateGroup_WithMembers_ShouldReturnGroupId()
    {
        // Arrange
        var members = new[] { RecipientNumber };
        const string groupName = "Test Group";

        _mockServer
            .Given(Request.Create()
                .WithPath("/v1/groups/*")
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.Created)
                .WithBodyAsJson(new { id = GroupId }));

        // Act
        await _client.CreateGroupAsync(x => x.WithName(groupName).WithMembers(members),
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }

    [Fact(Timeout = 15000)]
    public async Task AddGroupMember_ShouldSucceed()
    {
        // Arrange
        const string newMember = "+491700000000";

        _mockServer
            .Given(Request.Create()
                .WithPath(MockPath($"/v1/groups/{BotNumber}/{GroupId}/members"))
                .UsingPost()
                .WithBody(new JsonMatcher(new
                {
                    members = new[] { newMember }
                })))
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.Created)
                .WithBody("{}"));

        // Act
        await _client.AddGroupMemberAsync(GroupId, [newMember],
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }

    [Fact(Timeout = 15000)]
    public async Task RemoveGroupMember_ShouldSucceed()
    {
        // Arrange
        const string memberToRemove = "+491700000000";

        _mockServer
            .Given(Request.Create()
                .WithPath(MockPath($"/v1/groups/{BotNumber}/{GroupId}/members"))
                .UsingDelete()
                .WithBody(new JsonMatcher(new
                {
                    members = new[] { memberToRemove }
                })))
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithBody("{}"));

        // Act
        await _client.RemoveGroupMemberAsync(GroupId, [memberToRemove],
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }

    [Fact(Timeout = 15000)]
    public async Task GetGroups_ShouldReturnList()
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath("/v1/groups/*")
                .UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithBodyAsJson(new[] { new { id = GroupId, name = "Group 1" } }));

        // Act
        var result = await _client.GetGroupsAsync(cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Multiple(
            () => Assert.Single(_mockServer.LogEntries),
            () => Assert.Single(result));
    }

    [Fact(Timeout = 15000)]
    public async Task CreateGroup_EmptyResponse_ThrowsRequestException()
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath("/v1/groups/*")
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.Created)
                .WithBody(""));

        // Act
        var exception = await Assert.ThrowsAsync<Signal.Bot.Exceptions.RequestException>(() =>
            _client.CreateGroupAsync(x => x.WithName("Test").WithMembers(["+123"]),
                cancellationToken: TestContext.Current.CancellationToken));

        // Assert
        Assert.Multiple(
            () => Assert.Equal(HttpStatusCode.Created, exception.HttpStatusCode),
            () => Assert.Equal("Bot API answered without a response body although one was expected", exception.Message));
    }
}

