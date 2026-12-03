using System.Text.Json.Serialization;
using Signal.Bot.Types;

namespace Signal.Bot.Requests;

/// <summary>
/// Represents a request to retrieve a specific Signal group with typed member objects (<c>expand=true</c>).
/// Use <see cref="GetGroupRequest"/> for the plain identifier lists.
/// </summary>
/// <param name="Number">The phone number of the Signal account making the request.</param>
/// <param name="GroupId">The unique identifier of the group to retrieve.</param>
public record GetGroupExpandedRequest([property: JsonIgnore] string Number, [property: JsonIgnore] string GroupId)
    : RequestBase<ExpandedGroup>($"v1/groups/{Number}/{GroupId}", HttpMethod.Get)
{
    /// <inheritdoc />
    public override void AddQueryParameters(IQueryParameterRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.Add("expand", true);
    }
}
