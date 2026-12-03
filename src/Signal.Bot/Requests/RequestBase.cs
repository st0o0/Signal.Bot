using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Signal.Bot.Serialization;

namespace Signal.Bot.Requests;

/// <summary>
/// Base class for all Signal Bot API requests without a typed response.
/// Provides common functionality for HTTP method specification and JSON serialization.
/// </summary>
/// <param name="MethodName">The API endpoint method name (e.g., "v2/send", "v1/groups/{number}").</param>
/// <param name="Method">Optional HTTP method to use. Defaults to POST if not specified.</param>
public abstract record RequestBase(
    [property: JsonIgnore] string MethodName,
    [property: JsonIgnore] HttpMethod? Method = null) : IRequest
{
    /// <summary>
    /// Gets the HTTP method to use for this request. Defaults to POST if not specified in the constructor.
    /// </summary>
    [JsonIgnore]
    public HttpMethod HttpMethod => Method ?? HttpMethod.Post;
    /// <summary>
    /// Converts the request object to HTTP content using JSON serialization with Signal Bot API options.
    /// </summary>
    /// <returns>
    /// An <see cref="HttpContent"/> instance containing the JSON-serialized request body, or <see langword="null"/> for
    /// GET requests and for requests that have no body properties (route values and query parameters are never part of the body).
    /// </returns>
    /// <seealso cref="JsonBotAPI.Options"/>
    public virtual HttpContent? ToHttpContent()
    {
        var typeInfo = JsonBotAPI.Get(GetType());
        var hasBody = HttpMethod != HttpMethod.Get && typeInfo.Properties.Any(property => property.Get is not null);
        return hasBody ? JsonContent.Create(this, typeInfo) : null;
    }

    /// <summary>
    /// Adds the query string parameters of this request to <paramref name="registry"/>.
    /// Requests that define query parameters override this method and add every parameter that is set.
    /// </summary>
    /// <param name="registry">The registry that collects the query parameters.</param>
    public virtual void AddQueryParameters(IQueryParameterRegistry registry)
    {
    }
}

/// <inheritdoc />
public abstract record RequestBase<TResponse>(string MethodName, HttpMethod? Method = null)
    : RequestBase(MethodName, Method), IRequest<TResponse>;
