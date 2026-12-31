using System.Text.Json.Serialization;

namespace Tiltify.Client.Models;

/// <summary>One of the rewards a donor chose.</summary>
public sealed record TiltifyRewardClaim
{
    /// <summary>Gets the claim's ID.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>Gets the ID of the reward.</summary>
    [JsonPropertyName("reward_id")]
    public string? RewardId { get; init; }

    /// <summary>Gets how many of it were claimed.</summary>
    [JsonPropertyName("quantity")]
    public int? Quantity { get; init; }
}
