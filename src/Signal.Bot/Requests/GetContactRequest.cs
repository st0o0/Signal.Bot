using System.Text.Json.Serialization;
using Signal.Bot.Internal;
using Signal.Bot.Types;

namespace Signal.Bot.Requests;

/// <summary>
/// Represents a request to retrieve detailed information about a specific contact.
/// </summary>
/// <param name="Number">The phone number of the Signal account making the request.</param>
/// <param name="ContactId">The phone number or unique identifier of the contact to retrieve.</param>
public record GetContactRequest([property: JsonIgnore] string Number, [property: JsonIgnore] string ContactId)
    : RequestBase<Contact>($"v1/contacts/{Number}/{ContactId}", HttpMethod.Get)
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
