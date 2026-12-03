using System.Net;
using System.Text.Json;
using Signal.Bot.IntegrationTests.Utils;
using Signal.Bot.Serialization;
using Signal.Bot.Types;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Signal.Bot.IntegrationTests.Extensions;

public class GroupExtendedTests : IntegrationTestBase
{
    private const string GroupId = "group.ckRzaEd4VmRzNnJaASAEsasa";

    [Fact(Timeout = 5000)]
    public async Task GetGroup_ShouldReturnGroup()
    {
        // Arrange
        var group = new Group { Id = GroupId, Name = "Test Group" };
        var json = JsonSerializer.Serialize(group, JsonBotAPI.Options);
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/groups") && path.Contains(GroupId))
                .UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/json")
                .WithBody(json));

        // Act
        var result = await _client.GetGroupAsync(GroupId,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.NotNull(result);
        Assert.Multiple(
            () => Assert.Equal(GroupId, result.Id),
            () => Assert.Equal("Test Group", result.Name));
    }

    [Fact(Timeout = 5000)]
    public async Task UpdateGroup_ShouldSucceed()
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/groups") && path.Contains(GroupId) && !path.Contains("/admins"))
                .UsingPut())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK));

        // Act
        await _client.UpdateGroupAsync(GroupId, x => x.WithName("New Name"),
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }

    [Fact(Timeout = 5000)]
    public async Task RemoveGroup_ShouldSucceed()
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/groups") && path.EndsWith(GroupId))
                .UsingDelete())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK));

        // Act
        await _client.RemoveGroupAsync(GroupId,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }

    [Fact(Timeout = 5000)]
    public async Task AddGroupAdmin_ShouldSucceed()
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/groups") && path.Contains(GroupId) && path.EndsWith("/admins"))
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK));

        // Act
        await _client.AddGroupAdminAsync(GroupId, ["+491700000000"],
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }

    [Fact(Timeout = 5000)]
    public async Task RemoveGroupAdmin_ShouldSucceed()
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/groups") && path.Contains(GroupId) && path.EndsWith("/admins"))
                .UsingDelete())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK));

        // Act
        await _client.RemoveGroupAdminAsync(GroupId, ["+491700000000"],
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }

    [Fact(Timeout = 5000)]
    public async Task BlockGroup_ShouldSucceed()
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/groups") && path.Contains(GroupId) && path.EndsWith("/block"))
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK));

        // Act
        await _client.BlockGroupAsync(GroupId,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }

    [Fact(Timeout = 5000)]
    public async Task JoinGroup_ShouldSucceed()
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/groups") && path.Contains(GroupId) && path.EndsWith("/join"))
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK));

        // Act
        await _client.JoinGroupAsync(GroupId,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }

    [Fact(Timeout = 5000)]
    public async Task QuitGroup_ShouldSucceed()
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/groups") && path.Contains(GroupId) && path.EndsWith("/quit"))
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK));

        // Act
        await _client.QuitGroupAsync(GroupId,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }

    [Fact(Timeout = 5000)]
    public async Task PinMessage_ShouldSucceed()
    {
        // Arrange
        var timestamp = new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc);
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/groups") && path.Contains(GroupId) && path.EndsWith("/pin-message"))
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK));

        // Act
        await _client.PinMessageAsync(GroupId, RecipientNumber, timestamp, duration: 3600,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }

    [Fact(Timeout = 5000)]
    public async Task UnpinMessage_ShouldSucceed()
    {
        // Arrange
        var timestamp = new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc);
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/groups") && path.Contains(GroupId) && path.EndsWith("/pin-message"))
                .UsingDelete())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK));

        // Act
        await _client.UnpinMessageAsync(GroupId, RecipientNumber, timestamp,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }

    [Fact(Timeout = 5000)]
    public async Task GetGroupAvatar_ShouldReturnBytes()
    {
        // Arrange
        var avatarData = new byte[] { 0x89, 0x50, 0x4E, 0x47 };
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/groups") && path.Contains(GroupId) && path.EndsWith("/avatar"))
                .UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithBody(avatarData));

        // Act
        var result = await _client.GetGroupAvatarAsync(GroupId,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(avatarData, result);
    }
}
