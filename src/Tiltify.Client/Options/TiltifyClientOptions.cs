namespace Tiltify.Client.Options;

/// <summary>Where and how <see cref="TiltifyClientFactory"/> reaches Tiltify. Credentials are per client.</summary>
public sealed class TiltifyClientOptions
{
    /// <summary>Gets or sets Tiltify's address. Defaults to <c>https://v5api.tiltify.com</c>.</summary>
    public Uri BaseUrl { get; set; } = new("https://v5api.tiltify.com");

    /// <summary>Gets or sets how long before its expiry a token is refreshed. Defaults to one minute.</summary>
    public TimeSpan TokenRefreshBuffer { get; set; } = TimeSpan.FromMinutes(1);
}
