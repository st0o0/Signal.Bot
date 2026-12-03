using System.Text.Json.Serialization;
using Signal.Bot.Internal;

namespace Signal.Bot.Requests;

/// <summary>
/// Represents a request to generate a QR code link for linking a new device to the Signal account.
/// </summary>
public record GetQrCodeLinkRequest() : RequestBase("v1/qrcodelink", HttpMethod.Get)
{
    /// <summary>
    /// Gets or sets the name to assign to the new device being linked. Sent as the <c>device_name</c> query parameter; the server rejects an empty name.
    /// </summary>
    [JsonIgnore]
    [QueryParameter("device_name")]
    public string DeviceName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the QR code version to generate. Default is 10. Sent as the <c>qrcode_version</c> query parameter.
    /// </summary>
    /// <value>
    /// The QR code version number, typically between 1 and 40. Higher versions can store more data.
    /// </value>
    [JsonIgnore]
    [QueryParameter("qrcode_version")]
    public int QrCodeVersion { get; set; } = 10;

    /// <inheritdoc />
    public override void AddQueryParameters(IQueryParameterRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.Add("device_name", DeviceName);
        registry.Add("qrcode_version", QrCodeVersion);
    }
}
