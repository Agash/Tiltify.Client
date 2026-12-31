using System.Text.Json.Serialization;

namespace Tiltify.Client.Models;

/// <summary>A pledge by someone to match donations, which this donation counted toward.</summary>
public sealed record TiltifyDonationMatch
{
    /// <summary>Gets the match's ID.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>Gets what the match counts.</summary>
    [JsonPropertyName("match_type")]
    public TiltifyMatchType? MatchType { get; init; }

    /// <summary>Gets the name of who matches the donations.</summary>
    [JsonPropertyName("matched_by")]
    public string? MatchedBy { get; init; }

    /// <summary>Gets the amount of the match.</summary>
    [JsonPropertyName("amount")]
    public TiltifyAmount? Amount { get; init; }

    /// <summary>Gets the most the match gives.</summary>
    [JsonPropertyName("pledged_amount")]
    public TiltifyAmount? PledgedAmount { get; init; }

    /// <summary>Gets what the campaign had raised when the match started.</summary>
    [JsonPropertyName("started_at_amount")]
    public TiltifyAmount? StartedAtAmount { get; init; }

    /// <summary>Gets what the match has raised.</summary>
    [JsonPropertyName("total_amount_raised")]
    public TiltifyAmount? TotalAmountRaised { get; init; }

    /// <summary>Gets a value indicating whether the match is running.</summary>
    [JsonPropertyName("active")]
    public bool? Active { get; init; }

    /// <summary>Gets when it starts.</summary>
    [JsonPropertyName("starts_at")]
    public DateTimeOffset? StartsAt { get; init; }

    /// <summary>Gets when it ends.</summary>
    [JsonPropertyName("ends_at")]
    public DateTimeOffset? EndsAt { get; init; }

    /// <summary>Gets when it was completed.</summary>
    [JsonPropertyName("completed_at")]
    public DateTimeOffset? CompletedAt { get; init; }

    /// <summary>Gets the ID of the donation the match resulted in.</summary>
    [JsonPropertyName("donation_id")]
    public string? DonationId { get; init; }

    /// <summary>Gets when it was created.</summary>
    [JsonPropertyName("inserted_at")]
    public DateTimeOffset? InsertedAt { get; init; }

    /// <summary>Gets when it was last updated.</summary>
    [JsonPropertyName("updated_at")]
    public DateTimeOffset? UpdatedAt { get; init; }
}
