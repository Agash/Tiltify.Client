using System.Text.Json.Serialization;

namespace Tiltify.Client.Models;

/// <summary>The live stream shown on a fact's page.</summary>
public sealed record TiltifyLivestream
{
    /// <summary>Gets the service, for example <c>twitch</c>.</summary>
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>Gets the channel's name there.</summary>
    [JsonPropertyName("channel")]
    public string? Channel { get; init; }
}
