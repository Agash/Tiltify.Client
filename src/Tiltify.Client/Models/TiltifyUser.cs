using System.Text.Json.Serialization;

namespace Tiltify.Client.Models;

/// <summary>The user who owns a fact.</summary>
public sealed record TiltifyUser
{
    /// <summary>Gets the ID.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>Gets the user name.</summary>
    [JsonPropertyName("username")]
    public string? Username { get; init; }

    /// <summary>Gets the name in the profile's address.</summary>
    [JsonPropertyName("slug")]
    public string? Slug { get; init; }

    /// <summary>Gets the description on the profile.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>Gets the profile's address.</summary>
    [JsonPropertyName("url")]
    public Uri? Url { get; init; }

    /// <summary>Gets the profile picture.</summary>
    [JsonPropertyName("avatar")]
    public TiltifyImage? Avatar { get; init; }

    /// <summary>Gets the linked accounts.</summary>
    [JsonPropertyName("social")]
    public TiltifySocial? Social { get; init; }

    /// <summary>Gets everything raised so far, in US dollars.</summary>
    [JsonPropertyName("total_amount_raised")]
    public TiltifyAmount? TotalAmountRaised { get; init; }

    /// <summary>Gets the numeric ID of older API versions.</summary>
    [JsonPropertyName("legacy_id")]
    public long? LegacyId { get; init; }
}
