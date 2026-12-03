using System.Net;
using System.Text.Json;
using Signal.Bot.IntegrationTests.Utils;
using Signal.Bot.Serialization;
using Signal.Bot.Types;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Signal.Bot.IntegrationTests.Extensions;

public class IdentityAndContactTests : IntegrationTestBase
{
    [Fact(Timeout = 15000)]
    public async Task GetIdentities_ShouldReturnList()
    {
        // Arrange
        var identities = new List<Identity>
        {
            new()
            {
                Number = RecipientNumber,
                Status = IdentityStatus.TrustedVerified,
                Added = new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc)
            }
        };
        var json = JsonSerializer.Serialize(identities, JsonBotAPI.Options);
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/identities"))
                .UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/json")
                .WithBody(json));

        // Act
        var result = await _client.GetIdentitiesAsync(cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        var item = Assert.Single(result);
        Assert.Multiple(
            () => Assert.Equal(RecipientNumber, item.Number),
            () => Assert.Equal(IdentityStatus.TrustedVerified, item.Status));
    }

    [Fact(Timeout = 15000)]
    public async Task GetContacts_ShouldReturnList()
    {
        // Arrange
        var contacts = new List<Contact>
        {
            new()
            {
                Number = RecipientNumber,
                Name = "Test"
            }
        };
        var json = JsonSerializer.Serialize(contacts, JsonBotAPI.Options);
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/contacts"))
                .UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/json")
                .WithBody(json));

        // Act
        var result = await _client.GetContactsAsync(cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        var item = Assert.Single(result);
        Assert.Multiple(
            () => Assert.Equal(RecipientNumber, item.Number),
            () => Assert.Equal("Test", item.Name));
    }

    [Fact(Timeout = 15000)]
    public async Task Search_ShouldReturnResults()
    {
        // Arrange
        var results = new List<Search>
        {
            new()
            {
                Number = RecipientNumber,
                Registered = true
            }
        };
        var json = JsonSerializer.Serialize(results, JsonBotAPI.Options);
        _mockServer
            .Given(Request.Create()
                .WithPath(path => path.Contains("/search"))
                .UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/json")
                .WithBody(json));

        // Act
        var result = await _client.SearchNumbersAsync([RecipientNumber], cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        var item = Assert.Single(result);
        Assert.Multiple(
            () => Assert.Equal(RecipientNumber, item.Number),
            () => Assert.True(item.Registered));
    }

    [Fact(Timeout = 15000)]
    public async Task UpdateContact_ShouldSucceed()
    {
        // Arrange
        _mockServer
            .Given(Request.Create()
                .WithPath(MockPath($"/v1/contacts/{BotNumber}"))
                .UsingPut())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK));

        // Act
        await _client.UpdateContactAsync(RecipientNumber, name: "New Name", cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }
}
