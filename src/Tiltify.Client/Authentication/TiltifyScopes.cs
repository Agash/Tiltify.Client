namespace Tiltify.Client.Authentication;

/// <summary>What an access token may be used for.</summary>
public static class TiltifyScopes
{
    /// <summary>The public API.</summary>
    public const string Public = "public";

    /// <summary>The cause API, for causes and their fundraising events.</summary>
    public const string Cause = "cause";

    /// <summary>The private API's webhook subscriptions.</summary>
    public const string WebhooksWrite = "webhooks:write";
}
