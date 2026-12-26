using System.Diagnostics;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;

namespace Tiltify.Client.Authentication;

/// <summary>Signs each API request with a bearer token and the application's Client-Id header.</summary>
/// <param name="tokens">The applications' tokens.</param>
/// <param name="access">Who the client acts as.</param>
/// <param name="scope">The scope an application's token needs.</param>
internal sealed class TiltifyAuthenticationProvider(
    TiltifyTokenCache tokens,
    TiltifyAccess access,
    string scope
) : IAuthenticationProvider
{
    /// <inheritdoc/>
    public async Task AuthenticateRequestAsync(
        RequestInformation request,
        Dictionary<string, object>? additionalAuthenticationContext = null,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(request);

        string token = access switch
        {
            TiltifyCredentials application => await tokens
                .GetTokenAsync(application, scope, cancellationToken)
                .ConfigureAwait(false),
            TiltifyUserAccess user => await user.AccessToken(cancellationToken)
                .ConfigureAwait(false),
            _ => throw new UnreachableException(),
        };
        _ = request.Headers.TryAdd("Authorization", $"Bearer {token}");
        _ = request.Headers.TryAdd("Client-Id", access.ClientId);
    }
}
