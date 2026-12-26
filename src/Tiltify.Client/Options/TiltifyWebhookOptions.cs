namespace Tiltify.Client.Options;

/// <summary>How the deliveries of one webhook endpoint are verified.</summary>
public sealed class TiltifyWebhookOptions
{
    /// <summary>Gets the endpoint's signing secret from the Tiltify dashboard.</summary>
    public required string SigningSecret { get; init; }

    /// <summary>
    /// Gets how far a delivery's timestamp may be from now before it is refused as a replay. Tiltify's documentation
    /// says within the last minute; the default allows for clock skew and slow delivery. Null turns the check off.
    /// </summary>
    public TimeSpan? MaxTimestampAge { get; init; } = TimeSpan.FromMinutes(5);
}
