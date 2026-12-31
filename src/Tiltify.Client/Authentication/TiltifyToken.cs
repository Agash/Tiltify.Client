namespace Tiltify.Client.Authentication;

/// <summary>What Tiltify signs requests in with, and when it ends.</summary>
public sealed record TiltifyToken
{
    /// <summary>Gets the token requests are signed in with.</summary>
    public required string AccessToken { get; init; }

    /// <summary>Gets when the access token expires, by the clock of <see cref="TiltifyOAuthClient"/>.</summary>
    public required DateTimeOffset ExpiresAt { get; init; }

    /// <summary>Gets the token that gets the next one. A refresh returns a new one: store it.</summary>
    public string? RefreshToken { get; init; }

    /// <summary>Gets what the token may be used for, from <see cref="TiltifyScopes"/>; empty when Tiltify does not say.</summary>
    public IReadOnlyList<string> Scopes { get; init; } = [];

    /// <summary>Returns the token without its secrets.</summary>
    /// <returns>When it expires.</returns>
    public override string ToString() => $"{nameof(TiltifyToken)} {{ ExpiresAt = {ExpiresAt:O} }}";
}
