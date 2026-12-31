using System.Text.Json.Serialization;

namespace Tiltify.Client.Models;

/// <summary>Where someone can be found elsewhere: a user name for most services.</summary>
public sealed record TiltifySocial
{
    /// <summary>Gets the Twitch user name.</summary>
    [JsonPropertyName("twitch")]
    public string? Twitch { get; init; }

    /// <summary>Gets the YouTube channel ID.</summary>
    [JsonPropertyName("youtube")]
    public string? YouTube { get; init; }

    /// <summary>Gets the address of a Discord invite.</summary>
    [JsonPropertyName("discord")]
    public string? Discord { get; init; }

    /// <summary>Gets the TikTok user name.</summary>
    [JsonPropertyName("tiktok")]
    public string? TikTok { get; init; }

    /// <summary>Gets the Instagram user name.</summary>
    [JsonPropertyName("instagram")]
    public string? Instagram { get; init; }

    /// <summary>Gets the Facebook page's user name.</summary>
    [JsonPropertyName("facebook")]
    public string? Facebook { get; init; }

    /// <summary>Gets the Twitter user name.</summary>
    [JsonPropertyName("twitter")]
    public string? Twitter { get; init; }

    /// <summary>Gets the Snapchat user name.</summary>
    [JsonPropertyName("snapchat")]
    public string? Snapchat { get; init; }

    /// <summary>Gets the address of a website.</summary>
    [JsonPropertyName("website")]
    public string? Website { get; init; }
}
