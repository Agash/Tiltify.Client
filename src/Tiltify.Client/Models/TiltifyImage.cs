using System.Text.Json.Serialization;

namespace Tiltify.Client.Models;

/// <summary>A picture, with what an HTML <c>img</c> element needs.</summary>
public sealed record TiltifyImage
{
    /// <summary>Gets the picture's address.</summary>
    [JsonPropertyName("src")]
    public Uri? Source { get; init; }

    /// <summary>Gets a short description of the picture.</summary>
    [JsonPropertyName("alt")]
    public string? AlternativeText { get; init; }

    /// <summary>Gets the width in pixels.</summary>
    [JsonPropertyName("width")]
    public int? Width { get; init; }

    /// <summary>Gets the height in pixels.</summary>
    [JsonPropertyName("height")]
    public int? Height { get; init; }
}
