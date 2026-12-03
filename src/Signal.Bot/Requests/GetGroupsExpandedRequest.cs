using System.Text.Json.Serialization;
using Signal.Bot.Types;

namespace Signal.Bot.Requests;

/// <summary>
/// Represents a request to retrieve all Signal groups of the account with typed member objects
/// (<c>expand=true</c>). Use <see cref="GetGroupsRequest"/> for the plain identifier lists.
/// </summary>
/// <param name="Number">The phone number of the Signal account whose groups should be retrieved.</param>
public record GetGroupsExpandedRequest([property: JsonIgnore] string Number)
    : RequestBase<List<ExpandedGroup>>($"v1/groups/{Number}", HttpMethod.Get)
{
    /// <inheritdoc />
    public override void AddQueryParameters(IQueryParameterRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.Add("expand", true);
    }
}
