using System.Text.Json;
using System.Text.Json.Serialization;
using Tiltify.Client.Models;

namespace Tiltify.Client.Internal;

/// <summary>A delivery's body; <see cref="Meta"/> says what <see cref="Data"/> is.</summary>
internal sealed record TiltifyWebhookEnvelope
{
    /// <summary>Gets what the delivery is.</summary>
    [JsonPropertyName("meta")]
    public required TiltifyWebhookMeta Meta { get; init; }

    /// <summary>Gets what the event is about.</summary>
    [JsonPropertyName("data")]
    public required JsonElement Data { get; init; }
}
