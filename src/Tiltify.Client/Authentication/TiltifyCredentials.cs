namespace Tiltify.Client.Authentication;

/// <summary>
/// A Tiltify application's OAuth client credentials. One application can read any public campaign. The factory gets
/// and renews the access tokens.
/// </summary>
public sealed record TiltifyCredentials : TiltifyAccess
{
    /// <summary>Initializes a new instance of the <see cref="TiltifyCredentials"/> class.</summary>
    /// <param name="clientId">The application's client ID.</param>
    /// <param name="clientSecret">The application's client secret.</param>
    public TiltifyCredentials(string clientId, string clientSecret)
        : base(clientId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(clientSecret);
        ClientSecret = clientSecret;
    }

    /// <summary>Gets the application's client secret.</summary>
    public string ClientSecret { get; }

    /// <summary>Returns the credentials without the secret.</summary>
    /// <returns>The client ID.</returns>
    public override string ToString() =>
        $"{nameof(TiltifyCredentials)} {{ ClientId = {ClientId} }}";
}
