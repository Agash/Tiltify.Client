using System.Text.Json.Serialization;

namespace Tiltify.Client.Models;

/// <summary>The part of a cause's work the money is for, for example a region.</summary>
public sealed record TiltifyDirectedFunds
{
    /// <summary>Gets the ID.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>Gets the name.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>Gets the picture.</summary>
    [JsonPropertyName("image")]
    public TiltifyImage? Image { get; init; }

    /// <summary>Gets when it was created.</summary>
    [JsonPropertyName("inserted_at")]
    public DateTimeOffset? InsertedAt { get; init; }

    /// <summary>Gets when it was last updated.</summary>
    [JsonPropertyName("updated_at")]
    public DateTimeOffset? UpdatedAt { get; init; }
}
