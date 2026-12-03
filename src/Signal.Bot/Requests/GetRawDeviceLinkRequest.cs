using System.Text.Json.Serialization;
using Signal.Bot.Internal;
using Signal.Bot.Types;

namespace Signal.Bot.Requests;

/// <summary>
/// Represents a request to retrieve raw device linking information for provisioning a new device without a QR code.
/// </summary>
public record GetRawDeviceLinkRequest() : RequestBase<RawDeviceLink>("v1/qrcodelink/raw", HttpMethod.Get)
{
    /// <summary>
    /// Gets or sets the name to assign to the new device being linked. Sent as the <c>device_name</c> query parameter; the server rejects an empty name.
    /// </summary>
    [JsonIgnore]
    [QueryParameter("device_name")]
    public string DeviceName { get; set; } = string.Empty;

    /// <inheritdoc />
    public override void AddQueryParameters(IQueryParameterRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.Add("device_name", DeviceName);
    }
}
