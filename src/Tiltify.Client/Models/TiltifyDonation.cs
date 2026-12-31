using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace Tiltify.Client.Models;

/// <summary>A donation, as webhooks deliver it.</summary>
public sealed record TiltifyDonation
{
    /// <summary>Gets the donation ID.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// Gets the name the donor wants shown; <c>Anonymous</c> when they gave none or the donation was moderated.
    /// </summary>
    [JsonPropertyName("donor_name")]
    public string? DonorName { get; init; }

    /// <summary>Gets the donor's email; only in <c>private:</c> events.</summary>
    [JsonPropertyName("donor_email")]
    public string? DonorEmail { get; init; }

    /// <summary>Gets the public donor comment.</summary>
    [JsonPropertyName("donor_comment")]
    public string? DonorComment { get; init; }

    /// <summary>Gets the donation amount.</summary>
    [JsonPropertyName("amount")]
    public TiltifyAmount? Amount { get; init; }

    /// <summary>Gets the rewards the donor chose.</summary>
    [AllowNull]
    [JsonPropertyName("reward_claims")]
    public IReadOnlyList<TiltifyRewardClaim> RewardClaims
    {
        get => field ?? [];
        init;
    }

    /// <summary>
    /// Gets the reward of a donation with a single one. Tiltify marks it as deprecated; <see cref="RewardClaims"/> has
    /// all of them.
    /// </summary>
    [JsonPropertyName("reward_id")]
    public string? RewardId { get; init; }

    /// <summary>Gets the poll ID the donor voted for, if any.</summary>
    [JsonPropertyName("poll_id")]
    public string? PollId { get; init; }

    /// <summary>Gets the poll option ID selected by the donor, if any.</summary>
    [JsonPropertyName("poll_option_id")]
    public string? PollOptionId { get; init; }

    /// <summary>Gets the target ID associated with this donation, if any.</summary>
    [JsonPropertyName("target_id")]
    public string? TargetId { get; init; }

    /// <summary>Gets the team event ID associated with this donation, if applicable.</summary>
    [JsonPropertyName("team_event_id")]
    public string? TeamEventId { get; init; }

    /// <summary>Gets the campaign ID, when the donation was made to a campaign.</summary>
    [JsonPropertyName("campaign_id")]
    public string? CampaignId { get; init; }

    /// <summary>Gets the cause ID associated with this donation.</summary>
    [JsonPropertyName("cause_id")]
    public string? CauseId { get; init; }

    /// <summary>Gets the fundraising event ID, if applicable.</summary>
    [JsonPropertyName("fundraising_event_id")]
    public string? FundraisingEventId { get; init; }

    /// <summary>
    /// Gets whether this donation is a sustained (recurring) donation.
    /// </summary>
    [JsonPropertyName("sustained")]
    public bool? Sustained { get; init; }

    /// <summary>
    /// Gets the numeric ID of older API versions, to match donations that were stored with it.
    /// </summary>
    [JsonPropertyName("legacy_id")]
    public long? LegacyId { get; init; }

    /// <summary>Gets the donation matches this donation counted toward.</summary>
    [AllowNull]
    [JsonPropertyName("donation_matches")]
    public IReadOnlyList<TiltifyDonationMatch> DonationMatches
    {
        get => field ?? [];
        init;
    }

    /// <summary>
    /// Gets a value indicating whether this donation is itself the result of a donation match. Only a relayed donation
    /// says so.
    /// </summary>
    [JsonPropertyName("is_match")]
    public bool? IsMatch { get; init; }

    /// <summary>Gets how the payment stands. Only a relayed donation says so.</summary>
    [JsonPropertyName("payment_status")]
    public TiltifyPaymentStatus? PaymentStatus { get; init; }

    /// <summary>Gets the campaign, events and cause the donation went to.</summary>
    [AllowNull]
    [JsonPropertyName("facts")]
    public IReadOnlyList<TiltifyFactReference> Facts
    {
        get => field ?? [];
        init;
    }

    /// <summary>Gets the timestamp when the donation was completed.</summary>
    [JsonPropertyName("completed_at")]
    public DateTimeOffset? CompletedAt { get; init; }

    /// <summary>Gets the timestamp when the donation was created.</summary>
    [JsonPropertyName("created_at")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>Gets whether the donation was made anonymously.</summary>
    [JsonPropertyName("donor_anonymous")]
    public bool? DonorAnonymous { get; init; }

    /// <summary>Gets whether the donation is test data.</summary>
    [JsonPropertyName("test")]
    public bool? Test { get; init; }
}
