using System.Text.Json.Serialization;

namespace Tiltify.Client.Models;

/// <summary>The <c>meta</c> block of a Tiltify webhook delivery, as Tiltify's webhook documentation shows it.</summary>
public sealed record TiltifyWebhookMeta
{
    /// <summary>Gets the delivery id; the same id on a retried delivery.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>Gets the event type, <c>{scope}:{locality}:{event}</c> (e.g. <c>public:direct:donation_updated</c>).</summary>
    [JsonPropertyName("event_type")]
    public required string EventType { get; init; }

    /// <summary>Gets when Tiltify generated the event.</summary>
    [JsonPropertyName("generated_at")]
    public DateTimeOffset? GeneratedAt { get; init; }

    /// <summary>Gets when this delivery was attempted.</summary>
    [JsonPropertyName("attempted_at")]
    public DateTimeOffset? AttemptedAt { get; init; }

    /// <summary>Gets the id of what the subscription is on (the fact).</summary>
    [JsonPropertyName("subscription_source_id")]
    public string? SubscriptionSourceId { get; init; }

    /// <summary>Gets what kind of thing the subscription is on; <c>test</c> for a test delivery.</summary>
    [JsonPropertyName("subscription_source_type")]
    public string? SubscriptionSourceType { get; init; }

    /// <summary>Gets the id of the webhook relay, for a relayed donation.</summary>
    [JsonPropertyName("relay_id")]
    public string? RelayId { get; init; }

    /// <summary>
    /// Gets the id of the relay key the donation was made with: the one chosen when the key was created, or one Tiltify
    /// generated.
    /// </summary>
    [JsonPropertyName("relay_key_id")]
    public string? RelayKeyId { get; init; }

    /// <summary>Gets the text that was stored with the relay key.</summary>
    [JsonPropertyName("relay_metadata")]
    public string? RelayMetadata { get; init; }
}
