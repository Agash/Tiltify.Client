using Microsoft.Extensions.Options;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Tiltify.Client.Abstractions;
using Tiltify.Client.Authentication;
using Tiltify.Client.Generated;
using Tiltify.Client.Generated.Cause;
using Tiltify.Client.Generated.Private;
using Tiltify.Client.Options;

namespace Tiltify.Client;

/// <summary>
/// Creates API clients for any number of applications and users. Every request, token and API,
/// goes through the <see cref="HttpClientName"/> client from <see cref="IHttpClientFactory"/>, which
/// <c>AddTiltifyClient</c> configures with Kiota's middleware.
/// </summary>
public sealed class TiltifyClientFactory : ITiltifyClientFactory, IDisposable
{
    /// <summary>The name of the <see cref="HttpClient"/> every Tiltify request goes through.</summary>
    public const string HttpClientName = "Tiltify";

    private readonly IHttpClientFactory _httpClients;
    private readonly TiltifyClientOptions _options;
    private readonly TiltifyTokenCache _tokens;

    /// <summary>Initializes a new instance of the <see cref="TiltifyClientFactory"/> class.</summary>
    /// <param name="httpClients">Creates the <see cref="HttpClientName"/> clients.</param>
    /// <param name="options">Where Tiltify is.</param>
    /// <param name="timeProvider">The clock token lifetimes are measured with.</param>
    public TiltifyClientFactory(
        IHttpClientFactory httpClients,
        IOptions<TiltifyClientOptions> options,
        TimeProvider timeProvider
    )
    {
        ArgumentNullException.ThrowIfNull(httpClients);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(timeProvider);
        _httpClients = httpClients;
        _options = options.Value;
        _tokens = new TiltifyTokenCache(httpClients, _options, timeProvider);
    }

    /// <inheritdoc/>
    public TiltifyApiClient CreateApiClient(TiltifyAccess access) =>
        new(Adapter(access, TiltifyScopes.Public));

    /// <inheritdoc/>
    public TiltifyPrivateApiClient CreatePrivateApiClient(TiltifyAccess access) =>
        new(Adapter(access, TiltifyScopes.WebhooksWrite));

    /// <inheritdoc/>
    public TiltifyCauseApiClient CreateCauseApiClient(TiltifyAccess access) =>
        new(Adapter(access, TiltifyScopes.Cause));

    /// <inheritdoc/>
    public void Dispose() => _tokens.Dispose();

    private HttpClientRequestAdapter Adapter(TiltifyAccess access, string scope)
    {
        ArgumentNullException.ThrowIfNull(access);
        return new HttpClientRequestAdapter(
            new TiltifyAuthenticationProvider(_tokens, access, scope),
            httpClient: _httpClients.CreateClient(HttpClientName)
        )
        {
            BaseUrl = _options.BaseUrl.OriginalString.TrimEnd('/'),
        };
    }
}
