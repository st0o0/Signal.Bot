---
paths:
  - "src/Signal.Bot/Requests/**"
  - "src/Signal.Bot/Types/**"
  - "src/Signal.Bot/Serialization/**"
  - "src/Signal.Bot/Extensions.cs"
---

# Request/response pattern

## Request/Response pattern

Every API call is a `record` inheriting `RequestBase` (no response body) or
`RequestBase<TResponse>` (typed response). The base record takes the API
endpoint path and HTTP method (defaults to POST):

```csharp
// GET request with typed response
public record GetAccountsRequest() : RequestBase<List<string>>("v1/accounts", HttpMethod.Get);

// POST request with typed response
public record SendMessageRequest() : RequestBase<Acknowledged>("v2/send")
{
    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonPropertyName("recipients")]
    public string[]? Recipients { get; set; }
}
```

### Request pipeline

- **Response type is honest.** An endpoint that answers without a body (204, or 200/201 with an empty
  body) derives from `RequestBase` and is sent with the `Task`-returning `SendRequestAsync(IRequest, ...)`.
  An endpoint with a body derives from `RequestBase<TResponse>`; an empty body or a JSON `null` for it is a
  `RequestException` (never `default`/`null`). Do not use placeholder response types (`object`, `string`).
  Check the upstream handler in `api.go` for the real status and body, the swagger file is not always right.
- **Every request property is exactly one of three things**: a body property (`[JsonPropertyName]`), a route value
  (primary constructor parameter with `[property: JsonIgnore]`, part of `MethodName`) or a query parameter
  (`[JsonIgnore]` plus the internal `[QueryParameter("name")]` marker). `RequestShapeTests` enforces this.
  `[JsonIgnore]` and `required` cannot be combined (System.Text.Json throws), so query properties are not `required`.
- **Query parameters** are written by overriding `AddQueryParameters(IQueryParameterRegistry)` in the request: add
  every parameter that is set and omit `null`. `QueryParameterRegistry` escapes names and values
  (`+` becomes `%2B`), writes booleans as `true`/`false` (the server rejects `True`) and uses the invariant culture.
  `SendAsync`/`SendRequestAsync` append the registry a caller passes after the request's own parameters.
- **Body rule.** `ToHttpContent()` returns `null` (no body, no `Content-Type`) for GET and for requests without
  body properties; DELETE requests send a body only where upstream defines one (group admins/members, pin-message,
  polls, reactions, typing indicator, remote delete, local data).

### Adding a new API endpoint

1. Create the request record in `Requests/` (inherit `RequestBase` or
   `RequestBase<TResponse>`)
2. Create response type in `Types/` if needed
3. Add `[JsonSerializable(typeof(...))]` to `JsonBotSerializerContext` for
   request, response, and any collection types
4. Add extension method on `ISignalBotClient` in `Signal.Bot` namespace
5. Add unit test (inherit `BotTestBase`)
6. Add integration test (inherit `IntegrationTestBase`)
