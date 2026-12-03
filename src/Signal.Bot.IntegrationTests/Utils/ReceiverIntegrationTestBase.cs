using System.Net.Sockets;
using System.Text.Json;
using NSubstitute;
using Signal.Bot.Types;

namespace Signal.Bot.IntegrationTests.Utils;

public abstract class ReceiverIntegrationTestBase : IAsyncDisposable
{
    protected const string BotNumber = "+491701234567";
    protected const string RecipientNumber = "+491709876543";
    private static readonly DateTime _testTimestamp = new(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc);

    protected readonly WebSocketTestServer _testServer;
    protected readonly ISignalBotClient _mockClient;
    protected readonly IReceivedMessageHandler _mockHandler;

    protected ReceiverIntegrationTestBase()
    {
        var serverPort = GetAvailablePort();
        _testServer = new WebSocketTestServer(serverPort);

        _mockClient = Substitute.For<ISignalBotClient>();
        _mockHandler = Substitute.For<IReceivedMessageHandler>();

        _mockClient.BaseUrl.Returns($"localhost:{serverPort}");
        _mockClient.Number.Returns(BotNumber);
        _mockClient.JsonSerializerOptions.Returns(new JsonSerializerOptions());
    }

    public async ValueTask DisposeAsync()
    {
        await _testServer.DisposeAsync();
        GC.SuppressFinalize(this);
    }

    protected static ReceivedMessage CreateTestReceivedMessage(string message)
    {
        return new ReceivedMessage
        {
            Account = BotNumber,
            Envelope = new Envelope
            {
                Source = RecipientNumber,
                SourceNumber = RecipientNumber,
                SourceId = Guid.NewGuid(),
                Timestamp = _testTimestamp,
                DataMessage = new DataMessage
                {
                    Message = message,
                    Timestamp = _testTimestamp
                }
            }
        };
    }

    protected static ReceivedMessage CreateTestReceiptMessage()
    {
        return new ReceivedMessage
        {
            Account = BotNumber,
            Envelope = new Envelope
            {
                Source = RecipientNumber,
                SourceNumber = RecipientNumber,
                SourceId = Guid.NewGuid(),
                Timestamp = _testTimestamp,
                ReceiptMessage = new ReceiptMessage
                {
                    Type = "DELIVERY",
                    Timestamps = [_testTimestamp]
                }
            }
        };
    }

    protected static ReceivedMessage CreateTestTypingMessage()
    {
        return new ReceivedMessage
        {
            Account = BotNumber,
            Envelope = new Envelope
            {
                Source = RecipientNumber,
                SourceNumber = RecipientNumber,
                SourceId = Guid.NewGuid(),
                Timestamp = _testTimestamp,
                TypingMessage = new TypingMessage
                {
                    Action = TypingAction.Started,
                    Timestamp = _testTimestamp
                }
            }
        };
    }

    protected static ReceivedMessage CreateTestSyncMessage()
    {
        return new ReceivedMessage
        {
            Account = BotNumber,
            Envelope = new Envelope
            {
                Source = RecipientNumber,
                SourceNumber = RecipientNumber,
                SourceId = Guid.NewGuid(),
                Timestamp = _testTimestamp,
                SyncMessage = new SyncMessage
                {
                    ReadMessages = [new ReadMessage { Sender = string.Empty, Timestamp = _testTimestamp }]
                }
            }
        };
    }

    protected static ReceivedMessage CreateTestGroupMessage(string body, string groupId, string groupName)
    {
        var message = CreateTestReceivedMessage(body);
        message.Envelope!.DataMessage!.GroupInfo = new GroupInfo
        {
            Id = groupId,
            Name = groupName,
            Revision = 1
        };
        return message;
    }

    protected static ReceivedMessage CreateTestMessageWithAttachment(string body, string filename, string contentType)
    {
        var message = CreateTestReceivedMessage(body);
        message.Envelope!.DataMessage!.Attachments =
        [
            new Attachment
            {
                Id = Guid.NewGuid().ToString(),
                Filename = filename,
                ContentType = contentType,
                Size = 12345
            }
        ];
        return message;
    }

    protected static ReceivedMessage CreateTestMessageWithMultipleAttachments(string body, int attachmentCount)
    {
        var message = CreateTestReceivedMessage(body);
        var attachments = new List<Attachment>();
        for (var i = 0; i < attachmentCount; i++)
        {
            attachments.Add(new Attachment
            {
                Id = Guid.NewGuid().ToString(),
                Filename = $"file_{i}.pdf",
                ContentType = "application/pdf",
                Size = 12345 + i
            });
        }

        message.Envelope!.DataMessage!.Attachments = attachments;
        return message;
    }

    private static int GetAvailablePort()
    {
        var listener = new TcpListener(System.Net.IPAddress.Loopback, 0);
        listener.Start();
        var port = ((System.Net.IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }
}
