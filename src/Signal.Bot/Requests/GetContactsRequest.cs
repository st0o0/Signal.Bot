using System.Text.Json.Serialization;
using Signal.Bot.Internal;
using Signal.Bot.Types;

namespace Signal.Bot.Requests;

/// <summary>
/// Represents a request to retrieve all contacts stored in the Signal account.
/// </summary>
/// <param name="Number">The phone number of the Signal account whose contacts should be retrieved.</param>
public record GetContactsRequest([property: JsonIgnore] string Number)
    : RequestBase<List<Contact>>($"v1/contacts/{Number}", HttpMethod.Get)
{
    /// <summary>
    /// Gets or sets whether contacts are returned for all recipients, not only for the saved contacts.
    /// Sent as the <c>all_recipients</c> query parameter; omitted when <see langword="null"/>.
    /// </summary>
    [JsonIgnore]
    [QueryParameter("all_recipients")]
    public bool? AllRecipients { get; set; }

    /// <inheritdoc />
    public override void AddQueryParameters(IQueryParameterRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        if (AllRecipients is { } allRecipients)
        {
            registry.Add("all_recipients", allRecipients);
        }
    }
}
