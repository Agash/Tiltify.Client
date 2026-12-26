namespace Tiltify.Client.Webhooks;

/// <summary>The headers of Tiltify's v5 deliveries.</summary>
public static class TiltifyWebhookHeaders
{
    /// <summary>When the delivery was signed; part of the signed content.</summary>
    public const string Timestamp = "X-Tiltify-Timestamp";

    /// <summary>
    /// The signature: the HMAC-SHA256 of <c>{timestamp}.{body}</c> with the webhook's signing secret, in Base64.
    /// </summary>
    public const string Signature = "X-Tiltify-Signature";

    /// <summary>The API version, <c>v5</c>.</summary>
    public const string Version = "X-Tiltify-Version";

    /// <summary>The webhook endpoint the delivery is for.</summary>
    public const string Endpoint = "X-Tiltify-Endpoint";
}
