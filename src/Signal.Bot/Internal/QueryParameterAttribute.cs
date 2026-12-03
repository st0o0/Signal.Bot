namespace Signal.Bot.Internal;

/// <summary>
/// Marks a request property as a query string parameter of the endpoint. The property is never part of the JSON body
/// (it is also marked with <see cref="System.Text.Json.Serialization.JsonIgnoreAttribute"/>) and is written to the URL by
/// <see cref="Requests.IRequest.AddQueryParameters"/>. Reflection-free at runtime: the attribute only classifies
/// properties for the request shape guard in the unit tests.
/// </summary>
/// <param name="name">The query parameter name defined by the signal-cli REST API.</param>
[AttributeUsage(AttributeTargets.Property)]
internal sealed class QueryParameterAttribute(string name) : Attribute
{
    public string Name { get; } = name;
}
