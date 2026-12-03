using System.Net;
using Signal.Bot.IntegrationTests.Utils;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Signal.Bot.IntegrationTests.Extensions;

public class AttachmentTests : IntegrationTestBase
{
    [Fact(Timeout = 5000)]
    public async Task GetAttachments_ShouldReturnList()
    {
        // Arrange
        var attachmentIds = new[] { "id1", "id2" };
        _mockServer
            .Given(Request.Create()
                .WithPath("/v1/attachments")
                .UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithBodyAsJson(attachmentIds));

        // Act
        var result = await _client.GetAttachmentsAsync(cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains("id1", result);
        Assert.Contains("id2", result);
    }

    [Fact(Timeout = 5000)]
    public async Task GetAttachment_ShouldReturnBytes()
    {
        // Arrange
        const string attachmentId = "test-id";
        var content = "test content"u8.ToArray();
        _mockServer
            .Given(Request.Create()
                .WithPath($"/v1/attachments/{attachmentId}")
                .UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithBody(content));

        // Act
        var result = await _client.GetAttachmentAsync(attachmentId, cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(content, result);
    }

    [Fact(Timeout = 5000)]
    public async Task RemoveAttachment_ShouldSucceed()
    {
        // Arrange
        const string attachmentId = "test-id";
        _mockServer
            .Given(Request.Create()
                .WithPath($"/v1/attachments/{attachmentId}")
                .UsingDelete())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.NoContent));

        // Act
        await _client.RemoveAttachmentAsync(attachmentId, cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(_mockServer.LogEntries);
    }
}
