using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace Tiltify.Client.Models;

/// <summary>
/// A fact, Tiltify's word for whatever raises money: a campaign, a team campaign, a fundraising event or a cause.
/// </summary>
public sealed record TiltifyFact
{
    /// <summary>Gets the fact/campaign ID.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>Gets the campaign name.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>Gets the campaign slug used in URLs.</summary>
    [JsonPropertyName("slug")]
    public string? Slug { get; init; }

    /// <summary>Gets a short description of the campaign.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>Gets how far it is.</summary>
    [JsonPropertyName("status")]
    public TiltifyFactStatus? Status { get; init; }

    /// <summary>Gets who may support it with a campaign of their own.</summary>
    [JsonPropertyName("supporting_type")]
    public TiltifySupportingType? SupportingType { get; init; }

    /// <summary>Gets the user who owns it, when a user does.</summary>
    [JsonPropertyName("user")]
    public TiltifyUser? User { get; init; }

    /// <summary>Gets the team that owns it, when a team does.</summary>
    [JsonPropertyName("team")]
    public TiltifyTeam? Team { get; init; }

    /// <summary>Gets the picture.</summary>
    [JsonPropertyName("avatar")]
    public TiltifyImage? Avatar { get; init; }

    /// <summary>Gets the live stream shown on its page.</summary>
    [JsonPropertyName("livestream")]
    public TiltifyLivestream? Livestream { get; init; }

    /// <summary>Gets what it supports: its cause, fundraising event or team campaign.</summary>
    [AllowNull]
    [JsonPropertyName("parent_facts")]
    public IReadOnlyList<TiltifyFactReference> ParentFacts
    {
        get => field ?? [];
        init;
    }

    /// <summary>Gets what the cause uses the money for, when the fact names it.</summary>
    [JsonPropertyName("directed_funds")]
    public TiltifyDirectedFunds? DirectedFunds { get; init; }

    /// <summary>Gets a value indicating whether it has a schedule.</summary>
    [JsonPropertyName("has_schedule")]
    public bool? HasSchedule { get; init; }

    /// <summary>Gets the total amount raised directly by this campaign (excludes sub-campaigns).</summary>
    [JsonPropertyName("amount_raised")]
    public TiltifyAmount? AmountRaised { get; init; }

    /// <summary>Gets the total amount raised including all supporting sub-campaigns.</summary>
    [JsonPropertyName("total_amount_raised")]
    public TiltifyAmount? TotalAmountRaised { get; init; }

    /// <summary>Gets the current fundraising goal.</summary>
    [JsonPropertyName("goal")]
    public TiltifyAmount? Goal { get; init; }

    /// <summary>Gets the original fundraising goal before any updates.</summary>
    [JsonPropertyName("original_goal")]
    public TiltifyAmount? OriginalGoal { get; init; }

    /// <summary>Gets the fundraiser-facing public URL for this campaign.</summary>
    [JsonPropertyName("fact_url")]
    public Uri? FactUrl { get; init; }

    /// <summary>Gets the direct donation URL for this campaign.</summary>
    [JsonPropertyName("donate_url")]
    public Uri? DonateUrl { get; init; }

    /// <summary>Gets the ID of the parent cause this campaign belongs to.</summary>
    [JsonPropertyName("cause_id")]
    public string? CauseId { get; init; }

    /// <summary>Gets the ID of the parent fundraising event, if any.</summary>
    [JsonPropertyName("fundraising_event_id")]
    public string? FundraisingEventId { get; init; }

    /// <summary>Gets whether this campaign is currently accepting donations.</summary>
    [JsonPropertyName("active")]
    public bool? Active { get; init; }

    /// <summary>Gets when the fact was published, when it has been.</summary>
    [JsonPropertyName("published_at")]
    public DateTimeOffset? PublishedAt { get; init; }

    /// <summary>Gets when the fact was retired, when it has been.</summary>
    [JsonPropertyName("retired_at")]
    public DateTimeOffset? RetiredAt { get; init; }

    /// <summary>Gets the day it starts. Tiltify marks this as deprecated.</summary>
    [JsonPropertyName("starts_at")]
    public DateOnly? StartsOn { get; init; }

    /// <summary>Gets the day it ends. Tiltify marks this as deprecated.</summary>
    [JsonPropertyName("ends_at")]
    public DateOnly? EndsOn { get; init; }

    /// <summary>Gets when others can start to register campaigns that support it.</summary>
    [JsonPropertyName("start_supporting_at")]
    public DateTimeOffset? StartSupportingAt { get; init; }

    /// <summary>Gets when the registration of supporting campaigns ends.</summary>
    [JsonPropertyName("end_supporting_at")]
    public DateTimeOffset? EndSupportingAt { get; init; }

    /// <summary>Gets when supporting campaigns may be published.</summary>
    [JsonPropertyName("can_publish_supporting_at")]
    public DateTimeOffset? CanPublishSupportingAt { get; init; }

    /// <summary>Gets when it was created.</summary>
    [JsonPropertyName("inserted_at")]
    public DateTimeOffset? InsertedAt { get; init; }

    /// <summary>Gets when it was last updated.</summary>
    [JsonPropertyName("updated_at")]
    public DateTimeOffset? UpdatedAt { get; init; }
}
