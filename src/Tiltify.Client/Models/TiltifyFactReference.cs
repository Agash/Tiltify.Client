using System.Text.Json.Serialization;

namespace Tiltify.Client.Models;

/// <summary>A fact another one belongs to: its cause, fundraising event or campaign.</summary>
public sealed record TiltifyFactReference
{
    /// <summary>Gets the fact's ID.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>Gets the fact's name.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>Gets what kind of fact it is.</summary>
    [JsonPropertyName("usage_type")]
    public TiltifyFactType? Type { get; init; }
}
