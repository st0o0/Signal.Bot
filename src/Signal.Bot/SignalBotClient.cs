using System.Net.Http.Json;
using System.Text.Json;
using R3;
using Signal.Bot.Args;
using Signal.Bot.Exceptions;
using Signal.Bot.Requests;
using Signal.Bot.Serialization;

namespace Signal.Bot;

/// <summary>
/// Defines the core interface for interacting with the Signal Bot API, providing methods for sending requests and observing API interactions.
/// </summary>
public sealed class SignalBotClient : ISignalBotClient
{
    private readonly HttpClient _httpClient;
    private readonly SignalBotClientOptions _options;
    private readonly Subject<OnApiRequestArgs> _onApiRequest = new();
    private readonly Subject<OnApiResponseArgs> _onApiResponse = new();
    private readonly Subject<Exception> _onException = new();

    /// <summary>
    /// Initializes a new instance of the SignalBotClient with optional configuration.
    /// </summary>
    /// <param name="configure">Optional action to configure the client options via a builder.</param>
    public SignalBotClient(Action<SignalBotClientOptionsBuilder>? configure = null)
    {
        var builder = SignalBotClientOptionsBuilder.Create();
        configure?.Invoke(builder);
        _options = builder.Build();
        _httpClient = _options.HttpClient!;
        JsonSerializerOptions = JsonBotAPI.Options;
    }

    /// <summary>
    /// Gets the base URL of the Signal Bot API endpoint.
    /// </summary>
    public string BaseUrl => _options.BaseUrl;

    /// <summary>
    /// Gets the Signal phone number associated with this bot client.
    /// </summary>
    public string Number => _options.Number;

    /// <summary>
    /// Gets the JSON serialization options used for request and response serialization.
    /// </summary>
    public JsonSerializerOptions JsonSerializerOptions { get; }

    /// <summary>
    /// Observable stream of outgoing API request events for monitoring and logging purposes.
    /// </summary>
    public Observable<OnApiRequestArgs> OnApiRequest => _onApiRequest.AsObservable();

    /// <summary>
    /// Observable stream of incoming API response events for monitoring and logging purposes.
    /// </summary>
    public Observable<OnApiResponseArgs> OnApiResponse => _onApiResponse.AsObservable();

    /// <summary>
    /// Observable stream of exceptions that occur during API interactions.
    /// </summary>
    public Observable<Exception> OnException => _onException.AsObservable();

    /// <summary>
    /// Sends an HTTP request to the Signal Bot API and returns the raw HTTP response.
    /// </summary>
    /// <param name="request">The request to send.</param>
    /// <param name="queryParameters">
    /// Optional additional query parameters. They are appended to the query parameters the request itself defines
    /// (<see cref="IRequest.AddQueryParameters"/>), see <see cref="QueryParameterRegistry"/>.
    /// </param>
    /// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
    /// <returns>The HTTP response message. It always has a success status code.</returns>
    /// <exception cref="RequestException">
    /// Thrown when the server answers with a non-success status code (<see cref="RequestException.HttpStatusCode"/> and the
    /// server error message are set), when the request times out, or when the server cannot be reached
    /// (the <see cref="HttpRequestException"/> is the inner exception). The exception is also published on <see cref="OnException"/>.
    /// </exception>
    /// <exception cref="OperationCanceledException">Thrown when <paramref name="cancellationToken"/> is cancelled.</exception>
    public async Task<HttpResponseMessage> SendAsync(IRequest request,
        IQueryParameterRegistry? queryParameters = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var httpRequest = new HttpRequestMessage(request.HttpMethod, BuildRelativeUri(request, queryParameters))
            {
                Content = request.ToHttpContent()
            };
            _onApiRequest.OnNext(new OnApiRequestArgs(request, httpRequest));
            HttpResponseMessage httpResponse;
            try
            {
                httpResponse = await _httpClient
                    .SendAsync(httpRequest, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
            {
                throw new RequestException("Bot API Request timed out", exception);
            }
            catch (HttpRequestException exception)
            {
                throw new RequestException(exception.Message, exception);
            }

            if (!httpResponse.IsSuccessStatusCode)
            {
                using (httpResponse)
                {
                    throw await CreateExceptionAsync(httpResponse, cancellationToken).ConfigureAwait(false);
                }
            }

            _onApiResponse.OnNext(new OnApiResponseArgs(request, httpRequest, httpResponse));
            return httpResponse;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            Report(ex);
            throw;
        }
    }

    /// <summary>
    /// Sends a request to the Signal Bot API without expecting a response body.
    /// </summary>
    /// <param name="request">The request to send.</param>
    /// <param name="queryParameters">Optional query parameters to append to the request URL.</param>
    /// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
    /// <returns>A task that completes when the request is sent successfully.</returns>
    /// <exception cref="RequestException">Thrown when the request fails, see <see cref="SendAsync"/>.</exception>
    public async Task SendRequestAsync(
        IRequest request,
        IQueryParameterRegistry? queryParameters = null,
        CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(request, queryParameters, cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Sends a request to the Signal Bot API and deserializes the response to the specified type.
    /// </summary>
    /// <typeparam name="TResponse">The type to deserialize the response into.</typeparam>
    /// <param name="request">The request to send.</param>
    /// <param name="queryParameters">Optional query parameters to append to the request URL.</param>
    /// <param name="cancellationToken">Cancellation token to cancel the operation.</param>
    /// <returns>The deserialized response of type <typeparamref name="TResponse"/>.</returns>
    /// <exception cref="RequestException">
    /// Thrown when the request fails, see <see cref="SendAsync"/>, when the server answered successfully with an empty body
    /// or a JSON <c>null</c> although a response body is expected, or when the response body cannot be deserialized.
    /// Requests that do not return a body derive from <see cref="RequestBase"/> and use <see cref="SendRequestAsync(IRequest, IQueryParameterRegistry?, CancellationToken)"/>.
    /// </exception>
    public async Task<TResponse> SendRequestAsync<TResponse>(IRequest<TResponse> request,
        IQueryParameterRegistry? queryParameters = null,
        CancellationToken cancellationToken = default)
    {
        using var httpResponse = await SendAsync(request, queryParameters, cancellationToken: cancellationToken)
            .ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        var content = await httpResponse.Content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false);
        if (content.Length == 0)
        {
            throw ReportAndCreate(new RequestException(
                "Bot API answered without a response body although one was expected", httpResponse.StatusCode));
        }

        try
        {
            var response = JsonSerializer.Deserialize(content, JsonBotAPI.Get<TResponse>());
            if (response is null)
            {
                throw ReportAndCreate(new RequestException(
                    "Bot API answered with a null response body although one was expected", httpResponse.StatusCode));
            }

            return response;
        }
        catch (JsonException ex)
        {
            throw ReportAndCreate(new RequestException(
                "Bot API response could not be deserialized", httpResponse.StatusCode, ex));
        }
    }

    private static string BuildRelativeUri(IRequest request, IQueryParameterRegistry? additional)
    {
        var registry = new QueryParameterRegistry();
        request.AddQueryParameters(registry);
        var query = registry.Build();
        var extra = additional?.Build() ?? string.Empty;
        if (extra.Length > 0)
        {
            query = query.Length == 0 ? extra : $"{query}&{extra.TrimStart('?')}";
        }

        return request.MethodName + query;
    }

    private RequestException ReportAndCreate(RequestException exception)
    {
        Report(exception);
        return exception;
    }

    private void Report(Exception exception)
    {
        _onException.OnNext(exception);
        _onApiRequest.OnErrorResume(exception);
        _onApiResponse.OnErrorResume(exception);
    }

    private static async Task<RequestException> CreateExceptionAsync(HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        string? serverMessage = null;
        try
        {
            var content = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            serverMessage = JsonSerializer.Deserialize(content, JsonBotAPI.Get<Types.ErrorResponse>())?.Message;
        }
        catch (JsonException)
        {
            serverMessage = null; // not the documented error payload; the status line is used instead
        }

        var message = string.IsNullOrWhiteSpace(serverMessage)
            ? $"Bot API request failed with status code {(int)response.StatusCode} ({response.StatusCode})"
            : serverMessage;
        return new RequestException(message, response.StatusCode);
    }

    /// <summary>
    /// Releases the unmanaged resources used by the SignalBotClient and optionally releases the managed resources.
    /// </summary>
    /// <param name="disposing">True to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
    private void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        _httpClient.Dispose();
        _onApiRequest.OnCompleted();
        _onApiResponse.OnCompleted();
        _onException.OnCompleted();
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
