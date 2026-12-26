namespace Tiltify.Client.Authentication;

/// <summary>The application users sign in to.</summary>
public sealed record TiltifyOAuthOptions
{
    /// <summary>Gets the application's client ID.</summary>
    public required string ClientId { get; init; }

    /// <summary>Gets the application's client secret.</summary>
    public required string ClientSecret { get; init; }

    /// <summary>Gets the address Tiltify returns the user to, as registered for the application.</summary>
    public required Uri RedirectUri { get; init; }

    /// <summary>Gets Tiltify's address.</summary>
    public Uri BaseUrl { get; init; } = new("https://v5api.tiltify.com");

    /// <summary>Returns the options without the secret.</summary>
    /// <returns>The client ID and redirect address.</returns>
    public override string ToString() =>
        $"{nameof(TiltifyOAuthOptions)} {{ ClientId = {ClientId}, RedirectUri = {RedirectUri} }}";
}
