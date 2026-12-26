namespace Tiltify.Client.Authentication;

/// <summary>
/// Who a client acts as: an application (<see cref="TiltifyCredentials"/>) or a user who signed in to one
/// (<see cref="TiltifyUserAccess"/>).
/// </summary>
public closed record TiltifyAccess
{
    private protected TiltifyAccess(string clientId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(clientId);
        ClientId = clientId;
    }

    /// <summary>Gets the application's client ID.</summary>
    public string ClientId { get; }
}
