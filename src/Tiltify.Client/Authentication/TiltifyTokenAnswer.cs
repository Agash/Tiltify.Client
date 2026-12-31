using System.Text.Json.Serialization;

namespace Tiltify.Client.Authentication;

/// <summary>What Tiltify's token endpoint answers. The lifetime is in seconds.</summary>
internal sealed record TiltifyTokenAnswer
{
    [JsonPropertyName("access_token")]
    public required string AccessToken { get; init; }

    [JsonPropertyName("expires_in")]
    public required int ExpiresIn { get; init; }

    [JsonPropertyName("refresh_token")]
    public string? RefreshToken { get; init; }

    [JsonPropertyName("scope")]
    public string? Scope { get; init; }

    /// <summary>The token, its lifetime counted from <paramref name="now"/>.</summary>
    public TiltifyToken ToToken(DateTimeOffset now) =>
        new()
        {
            AccessToken = AccessToken,
            ExpiresAt = now.AddSeconds(ExpiresIn),
            RefreshToken = RefreshToken,
            Scopes = Scope?.Split(' ', StringSplitOptions.RemoveEmptyEntries) ?? [],
        };
}
