namespace Tiltify.Client.Authentication;

/// <summary>A user who signed in to an application through <see cref="TiltifyOAuthClient"/>.</summary>
public sealed record TiltifyUserAccess : TiltifyAccess
{
    /// <summary>Initializes a new instance of the <see cref="TiltifyUserAccess"/> class.</summary>
    /// <param name="clientId">The client ID of the application the user signed in to.</param>
    /// <param name="accessToken">Returns an access token that is valid now. It is asked before every request.</param>
    public TiltifyUserAccess(
        string clientId,
        Func<CancellationToken, ValueTask<string>> accessToken
    )
        : base(clientId)
    {
        ArgumentNullException.ThrowIfNull(accessToken);
        AccessToken = accessToken;
    }

    /// <summary>Gets what returns the user's current access token.</summary>
    public Func<CancellationToken, ValueTask<string>> AccessToken { get; }

    /// <summary>Returns whose access it is.</summary>
    /// <returns>The client ID.</returns>
    public override string ToString() => $"{nameof(TiltifyUserAccess)} {{ ClientId = {ClientId} }}";
}
