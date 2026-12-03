using System.Text.Json.Serialization;
using Signal.Bot.Internal;
using Signal.Bot.Types;

namespace Signal.Bot.Requests;

/// <summary>
/// Represents a request to receive the incoming Signal messages that are queued for the account (signal-cli normal and native mode).
/// The server answers with a JSON array of received messages; in json-rpc mode the endpoint is a WebSocket and
/// <see cref="SignalBotReceiver"/> is used instead.
/// </summary>
/// <param name="Number">The phone number of the Signal account receiving messages.</param>
public record GetReceivedMessagesRequest([property: JsonIgnore] string Number)
    : RequestBase<List<ReceivedMessage>>($"v1/receive/{Number}", HttpMethod.Get)
{
    /// <summary>
    /// Gets or sets: Seconds to wait for new messages. Sent as the <c>timeout</c> query parameter; omitted when <see langword="null"/>.
    /// </summary>
    [JsonIgnore]
    [QueryParameter("timeout")]
    public int? Timeout { get; set; }

    /// <summary>
    /// Gets or sets: Skip downloading attachments. Sent as the <c>ignore_attachments</c> query parameter; omitted when <see langword="null"/>.
    /// </summary>
    [JsonIgnore]
    [QueryParameter("ignore_attachments")]
    public bool? IgnoreAttachments { get; set; }

    /// <summary>
    /// Gets or sets: Ignore story messages. Sent as the <c>ignore_stories</c> query parameter; omitted when <see langword="null"/>.
    /// </summary>
    [JsonIgnore]
    [QueryParameter("ignore_stories")]
    public bool? IgnoreStories { get; set; }

    /// <summary>
    /// Gets or sets: Skip avatar downloads. Sent as the <c>ignore_avatars</c> query parameter; omitted when <see langword="null"/>.
    /// </summary>
    [JsonIgnore]
    [QueryParameter("ignore_avatars")]
    public bool? IgnoreAvatars { get; set; }

    /// <summary>
    /// Gets or sets: Skip sticker pack downloads. Sent as the <c>ignore_stickers</c> query parameter; omitted when <see langword="null"/>.
    /// </summary>
    [JsonIgnore]
    [QueryParameter("ignore_stickers")]
    public bool? IgnoreStickers { get; set; }

    /// <summary>
    /// Gets or sets: Maximum number of messages to receive. Sent as the <c>max_messages</c> query parameter; omitted when <see langword="null"/>.
    /// </summary>
    [JsonIgnore]
    [QueryParameter("max_messages")]
    public int? MaxMessages { get; set; }

    /// <summary>
    /// Gets or sets: Send read receipts for the received messages. Sent as the <c>send_read_receipts</c> query parameter; omitted when <see langword="null"/>.
    /// </summary>
    [JsonIgnore]
    [QueryParameter("send_read_receipts")]
    public bool? SendReadReceipts { get; set; }

    /// <inheritdoc />
    public override void AddQueryParameters(IQueryParameterRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        if (Timeout is { } timeout)
        {
            registry.Add("timeout", timeout);
        }

        if (IgnoreAttachments is { } ignoreAttachments)
        {
            registry.Add("ignore_attachments", ignoreAttachments);
        }

        if (IgnoreStories is { } ignoreStories)
        {
            registry.Add("ignore_stories", ignoreStories);
        }

        if (IgnoreAvatars is { } ignoreAvatars)
        {
            registry.Add("ignore_avatars", ignoreAvatars);
        }

        if (IgnoreStickers is { } ignoreStickers)
        {
            registry.Add("ignore_stickers", ignoreStickers);
        }

        if (MaxMessages is { } maxMessages)
        {
            registry.Add("max_messages", maxMessages);
        }

        if (SendReadReceipts is { } sendReadReceipts)
        {
            registry.Add("send_read_receipts", sendReadReceipts);
        }
    }
}
