using System.Text.Json;
using Tiltify.Client.Serialization;

namespace Tiltify.Client.Authentication;

/// <summary>Signs users in to an application, renews their tokens and revokes them.</summary>
/// <param name="httpClient">Sends the requests. The caller owns it.</param>
/// <param name="options">The app.</param>
/// <param name="timeProvider">The clock token lifetimes are measured with; null is the system's.</param>
public sealed class TiltifyOAuthClient(
    HttpClient httpClient,
    TiltifyOAuthOptions options,
    TimeProvider? timeProvider = null
)
{
    private readonly HttpClient _httpClient = httpClient
        ?? throw new ArgumentNullException(nameof(httpClient));

    private readonly TiltifyOAuthOptions _options = options
        ?? throw new ArgumentNullException(nameof(options));

    private readonly TimeProvider _time = timeProvider ?? TimeProvider.System;

    /// <summary>The address that asks the user to sign in.</summary>
    /// <param name="scopes">What the application may do, from <see cref="TiltifyScopes"/>.</param>
    /// <param name="state">Comes back with the code, to tell the answer belongs to this request.</param>
    /// <returns>The address to open in the user's browser.</returns>
    public Uri BuildAuthorizationUrl(IEnumerable<string> scopes, string state)
    {
        ArgumentNullException.ThrowIfNull(scopes);
        ArgumentException.ThrowIfNullOrWhiteSpace(state);
        (string Name, string Value)[] query =
        [
            ("response_type", "code"),
            ("client_id", _options.ClientId),
            ("redirect_uri", _options.RedirectUri.OriginalString),
            ("scope", string.Join(' ', scopes)),
            ("state", state),
        ];
        return new Uri(
            _options.BaseUrl,
            "/oauth/authorize?"
                + string.Join(
                    '&',
                    query.Select(static part => $"{part.Name}={Uri.EscapeDataString(part.Value)}")
                )
        );
    }

    /// <summary>Exchanges the code Tiltify returned the user with for tokens.</summary>
    /// <param name="code">The code.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The tokens.</returns>
    /// <exception cref="HttpRequestException">Tiltify refused the code.</exception>
    public Task<TiltifyToken> ExchangeCodeAsync(
        string code,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        return RequestAsync(
            [
                new("grant_type", "authorization_code"),
                new("code", code),
                new("redirect_uri", _options.RedirectUri.OriginalString),
            ],
            cancellationToken
        );
    }

    /// <summary>Gets new tokens for an expired or expiring access token. Run one refresh at a time.</summary>
    /// <param name="refreshToken">The newest refresh token.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The new tokens, with a new refresh token.</returns>
    /// <exception cref="HttpRequestException">Tiltify refused the refresh token; the user must sign in again.</exception>
    public Task<TiltifyToken> RefreshAsync(
        string refreshToken,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(refreshToken);
        return RequestAsync(
            [new("grant_type", "refresh_token"), new("refresh_token", refreshToken)],
            cancellationToken
        );
    }

    /// <summary>Ends a sign-in: revokes an access token, or the one a refresh token belongs to.</summary>
    /// <param name="token">The access or refresh token.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>A task that completes when the token is revoked.</returns>
    /// <exception cref="HttpRequestException">Tiltify refused.</exception>
    public async Task RevokeAsync(string token, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token);
        using HttpResponseMessage response = await PostAsync(
                new Uri(_options.BaseUrl, "/oauth/revoke"),
                [new("token", token)],
                cancellationToken
            )
            .ConfigureAwait(false);
    }

    private async Task<TiltifyToken> RequestAsync(
        IEnumerable<KeyValuePair<string, string>> form,
        CancellationToken cancellationToken
    )
    {
        using HttpResponseMessage response = await PostAsync(
                new Uri(_options.BaseUrl, "/oauth/token"),
                form,
                cancellationToken
            )
            .ConfigureAwait(false);
        TiltifyTokenAnswer answer = await response
            .Content.ReadFromJsonAsync(
                TiltifyJsonContext.Default.TiltifyTokenAnswer,
                cancellationToken
            )
            .ConfigureAwait(false)
            ?? throw new JsonException("Tiltify answered the token request with null.");
        return answer.ToToken(_time.GetUtcNow());
    }

    private async Task<HttpResponseMessage> PostAsync(
        Uri address,
        IEnumerable<KeyValuePair<string, string>> form,
        CancellationToken cancellationToken
    )
    {
        using FormUrlEncodedContent content = new([
            .. form,
            new("client_id", _options.ClientId),
            new("client_secret", _options.ClientSecret),
        ]);
        HttpResponseMessage response = await _httpClient
            .PostAsync(address, content, cancellationToken)
            .ConfigureAwait(false);
        return response.EnsureSuccessStatusCode();
    }
}
