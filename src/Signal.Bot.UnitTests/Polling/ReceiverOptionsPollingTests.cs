using Signal.Bot.Internal;

namespace Signal.Bot.UnitTests.Polling;

public class ReceiverOptionsPollingTests
{
    [Fact]
    public void AsQueryParameter_DefaultOptions_ReturnsCorrectQueryString()
    {
        // Arrange
        var options = new ReceiverOptionsBuilder().Build();

        // Act
        var result = options.AsQueryParameter().Build();

        // Assert
        // Default: timeout=30, ignore_attachments=false, ignore_stories=false, max_messages=100, send_read_receipts=false
        Assert.Equal("?timeout=30&ignore_attachments=false&ignore_stories=false&max_messages=100&send_read_receipts=false", result);
    }

    [Fact]
    public void AsQueryParameter_CustomOptions_ReturnsCorrectQueryString()
    {
        // Arrange
        var options = new ReceiverOptionsBuilder()
            .WithTimeout(TimeSpan.FromSeconds(10))
            .WithIgnoreAttachments(true)
            .WithMaxMessages(50)
            .WithReadReceipts(true)
            .Build();

        // Act
        var result = options.AsQueryParameter().Build();

        // Assert
        Assert.Equal("?timeout=10&ignore_attachments=true&ignore_stories=false&max_messages=50&send_read_receipts=true", result);
    }
}

