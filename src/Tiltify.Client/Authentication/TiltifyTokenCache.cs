using System.Collections.Concurrent;
using Tiltify.Client.Options;
using Tiltify.Client.Serialization;

namespace Tiltify.Client.Authentication;

/// <summary>
/// Client-credentials access tokens, one per client ID and scope, fetched on first use and refreshed shortly before they expire.
/// A changed secret for a client ID replaces its token.
/// </summary>
internal sealed class TiltifyTokenCache(
    IHttpClientFactory httpClients,
    TiltifyClientOptions options,
    TimeProvider time
) : IDisposable
{
    private readonly ConcurrentDictionary<(string ClientId, string Scope), Slot> _slots = new();

    public async Task<string> GetTokenAsync(
        TiltifyCredentials credentials,
        string scope,
        CancellationToken cancellationToken
    )
    {
        Slot slot = _slots.AddOrUpdate(
            (credentials.ClientId, scope),
            static (_, secret) => new Slot(secret),
            static (_, existing, secret) =>
                string.Equals(existing.Secret, secret, StringComparison.Ordinal)
                    ? existing
                    : new Slot(secret),
            credentials.ClientSecret
        );

        if (slot.TryGetFresh(time.GetUtcNow() + options.TokenRefreshBuffer) is { } cached)
        {
            return cached;
        }

        await slot.Gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (slot.TryGetFresh(time.GetUtcNow() + options.TokenRefreshBuffer) is { } refreshed)
            {
                return refreshed;
            }

            TiltifyToken token = await FetchAsync(credentials, scope, cancellationToken)
                .ConfigureAwait(false);
            slot.Set(token.AccessToken, token.ExpiresAt);
            return token.AccessToken;
        }
        finally
        {
            _ = slot.Gate.Release();
        }
    }

    public void Dispose()
    {
        foreach (Slot slot in _slots.Values)
        {
            slot.Gate.Dispose();
        }
    }

    private async Task<TiltifyToken> FetchAsync(
        TiltifyCredentials credentials,
        string scope,
        CancellationToken cancellationToken
    )
    {
        using HttpRequestMessage request = new(
            HttpMethod.Post,
            new Uri(options.BaseUrl, "/oauth/token")
        )
        {
            Content = new FormUrlEncodedContent([
                new KeyValuePair<string, string>("client_id", credentials.ClientId),
                new KeyValuePair<string, string>("client_secret", credentials.ClientSecret),
                new KeyValuePair<string, string>("grant_type", "client_credentials"),
                new KeyValuePair<string, string>("scope", scope),
            ]),
        };

        HttpClient http = httpClients.CreateClient(TiltifyClientFactory.HttpClientName);
        using HttpResponseMessage response = await http.SendAsync(request, cancellationToken)
            .ConfigureAwait(false);
        _ = response.EnsureSuccessStatusCode();

        TiltifyTokenAnswer? answer = await response
            .Content.ReadFromJsonAsync(
                TiltifyJsonContext.Default.TiltifyTokenAnswer,
                cancellationToken
            )
            .ConfigureAwait(false);
        return answer is { AccessToken.Length: > 0 }
            ? answer.ToToken(time.GetUtcNow())
            : throw new InvalidOperationException(
                "Tiltify's token endpoint returned no access token."
            );
    }

    private sealed class Slot(string secret)
    {
        private AccessToken? _token;

        public string Secret { get; } = secret;

        public SemaphoreSlim Gate { get; } = new(1, 1);

        public string? TryGetFresh(DateTimeOffset validUntil) =>
            Volatile.Read(ref _token) is { } token && validUntil < token.Expiry
                ? token.Value
                : null;

        public void Set(string token, DateTimeOffset expiry) =>
            Volatile.Write(ref _token, new AccessToken(token, expiry));

        private sealed record AccessToken(string Value, DateTimeOffset Expiry);
    }
}
