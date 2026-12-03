using System.Text.Json.Serialization;
using Signal.Bot.Internal;
using Signal.Bot.Types;

namespace Signal.Bot.Requests;

/// <summary>
/// Represents a request to search for Signal users by their phone numbers to check registration status.
/// </summary>
/// <param name="Number">The phone number of the Signal account performing the search.</param>
public record SearchNumbersRequest([property: JsonIgnore] string Number) : RequestBase<List<Search>>($"v1/search/{Number}", HttpMethod.Get)
{
    /// <summary>
    /// Gets or sets the phone numbers to look up. Sent as repeated <c>numbers</c> query parameters
    /// (<c>?numbers=%2B49170&amp;numbers=%2B49171</c>); the server rejects the request when none is given.
    /// </summary>
    [JsonIgnore]
    [QueryParameter("numbers")]
    public string[]? Numbers { get; set; }

    /// <inheritdoc />
    public override void AddQueryParameters(IQueryParameterRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        if (Numbers is not null)
        {
            registry.AddRange("numbers", Numbers);
        }
    }
}
