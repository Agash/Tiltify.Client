using Tiltify.Client.Authentication;
using Tiltify.Client.Generated;
using Tiltify.Client.Generated.Cause;
using Tiltify.Client.Generated.Private;

namespace Tiltify.Client.Abstractions;

/// <summary>
/// Creates clients for Tiltify's APIs. Clients are cheap; an application's tokens are cached across them.
/// </summary>
public interface ITiltifyClientFactory
{
    /// <summary>A client for the public API: campaigns, donations, polls, rewards, targets and the rest.</summary>
    /// <param name="access">Who the client acts as.</param>
    /// <returns>The client.</returns>
    TiltifyApiClient CreateApiClient(TiltifyAccess access);

    /// <summary>A client for the private API: webhook subscriptions and relay keys.</summary>
    /// <param name="access">Who the client acts as. A user's token needs <see cref="TiltifyScopes.WebhooksWrite"/>.</param>
    /// <returns>The client.</returns>
    TiltifyPrivateApiClient CreatePrivateApiClient(TiltifyAccess access);

    /// <summary>A client for the cause API: what a cause may read about its own fundraising.</summary>
    /// <param name="access">Who the client acts as. A user's token needs <see cref="TiltifyScopes.Cause"/>.</param>
    /// <returns>The client.</returns>
    TiltifyCauseApiClient CreateCauseApiClient(TiltifyAccess access);
}
