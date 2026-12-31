using System.Security.Cryptography;
using System.Text;
using Agash.Webhook.Abstractions;
using Tiltify.Client.Events;
using Tiltify.Client.Models;
using Tiltify.Client.Options;
using Tiltify.Client.Webhooks;

namespace Tiltify.Client.Tests.Webhooks;

/// <summary>Tiltify's deliveries, from the signed request to the typed event.</summary>
[TestClass]
public sealed class TiltifyWebhookHandlerTests(TestContext testContext)
{
    private const string Secret = "test-signing-secret";

    // The documented example's send time.
    private const string SentAt = "2023-04-18T16:49:00.617031Z";

    private const string Donation = """
        {
          "meta": {
            "id": "delivery-abc",
            "event_type": "public:direct:donation_updated",
            "generated_at": "2024-03-28T10:00:00Z",
            "subscription_source_id": "sub-1",
            "subscription_source_type": "Campaign",
            "attempted_at": "2023-04-18T16:49:00.617031Z"
          },
          "data": {
            "id": "don-1",
            "donor_name": "TestDonor",
            "donor_comment": "For the cause!",
            "amount": { "value": "25.00", "currency": "USD" },
            "campaign_id": "camp-1",
            "cause_id": "cause-1",
            "completed_at": "2024-03-28T10:00:00Z",
            "donor_anonymous": false,
            "test": false
          }
        }
        """;

    private const string Fact = """
        {
          "meta": {
            "id": "delivery-fact-1",
            "event_type": "public:direct:fact_updated",
            "generated_at": "2024-03-28T10:00:00Z",
            "subscription_source_id": "sub-3",
            "subscription_source_type": "Campaign",
            "attempted_at": "2023-04-18T16:49:00.617031Z"
          },
          "data": {
            "id": "fact-1",
            "name": "Speedrun",
            "description": "Finish game any%",
            "value": "1500.00",
            "campaign_id": "camp-1",
            "active": true,
            "status": "retired",
            "published_at": "2024-03-01T12:00:00Z",
            "retired_at": "2024-03-28T08:59:00Z",
            "updated_at": "2024-03-28T09:00:00Z"
          }
        }
        """;

    [TestMethod]
    [DataRow(TiltifyWebhookEventNames.DirectDonationUpdated, true, false)]
    [DataRow(TiltifyWebhookEventNames.IndirectDonationUpdated, false, false)]
    [DataRow(TiltifyWebhookEventNames.PrivateDirectDonationUpdated, true, true)]
    [DataRow(TiltifyWebhookEventNames.PrivateIndirectDonationUpdated, false, true)]
    public async Task HandleAsync_DonationEvent_ReadsTheDonation(
        string eventType,
        bool isDirect,
        bool isPrivate
    )
    {
        string delivery = Donation.Replace(
            TiltifyWebhookEventNames.DirectDonationUpdated,
            eventType,
            StringComparison.Ordinal
        );
        if (isPrivate)
        {
            // Only private events carry the donor's address.
            delivery = delivery.Replace(
                "\"donor_comment\"",
                "\"donor_email\": \"donor@example.com\", \"donor_comment\"",
                StringComparison.Ordinal
            );
        }

        WebhookHandleResult<TiltifyWebhookEvent> result = await HandleAsync(delivery);

        Assert.IsTrue(result.IsAuthenticated);
        Assert.IsTrue(result.IsKnownEvent);
        Assert.AreEqual(200, result.Response.StatusCode);
        TiltifyDonationWebhookEvent donation = Assert.IsInstanceOfType<TiltifyDonationWebhookEvent>(
            result.Event
        );
        Assert.AreEqual("delivery-abc", donation.DeliveryId);
        Assert.AreEqual(eventType, donation.EventName);
        Assert.AreEqual(isDirect, donation.IsDirect);
        Assert.AreEqual(isPrivate, donation.IsPrivate);
        Assert.AreEqual(
            new DateTimeOffset(2024, 3, 28, 10, 0, 0, TimeSpan.Zero),
            donation.GeneratedAt
        );
        Assert.AreEqual("don-1", donation.Data.Id);
        Assert.AreEqual("TestDonor", donation.Data.DonorName);
        Assert.AreEqual(isPrivate ? "donor@example.com" : null, donation.Data.DonorEmail);
        Assert.IsNotNull(donation.Data.Amount);
        Assert.AreEqual(25.00m, donation.Data.Amount.Value);
        Assert.AreEqual("USD", donation.Data.Amount.Currency);
    }

    [TestMethod]
    [DataRow("unpublished", TiltifyFactStatus.Unpublished)]
    [DataRow("published", TiltifyFactStatus.Published)]
    [DataRow("archived", TiltifyFactStatus.Unknown)]
    [DataRow("2", TiltifyFactStatus.Unknown)]
    public async Task HandleAsync_FactEvent_ReadsAStatusEvenWhenItIsNew(
        string status,
        TiltifyFactStatus expected
    )
    {
        WebhookHandleResult<TiltifyWebhookEvent> result = await HandleAsync(
            Fact.Replace("\"retired\"", $"\"{status}\"", StringComparison.Ordinal)
        );

        TiltifyFactWebhookEvent fact = Assert.IsInstanceOfType<TiltifyFactWebhookEvent>(
            result.Event
        );
        Assert.AreEqual(expected, fact.Data.Status);
    }

    [TestMethod]
    public async Task HandleAsync_FactEvent_ReadsTheFact()
    {
        WebhookHandleResult<TiltifyWebhookEvent> result = await HandleAsync(Fact);

        Assert.IsTrue(result.IsKnownEvent);
        TiltifyFactWebhookEvent fact = Assert.IsInstanceOfType<TiltifyFactWebhookEvent>(
            result.Event
        );
        Assert.IsTrue(fact.IsDirect);
        Assert.AreEqual("fact-1", fact.Data.Id);
        Assert.AreEqual("Speedrun", fact.Data.Name);
        Assert.IsTrue(fact.Data.Active);
        Assert.AreEqual(TiltifyFactStatus.Retired, fact.Data.Status);
        Assert.AreEqual(
            new DateTimeOffset(2024, 3, 1, 12, 0, 0, TimeSpan.Zero),
            fact.Data.PublishedAt
        );
        Assert.AreEqual(
            new DateTimeOffset(2024, 3, 28, 8, 59, 0, TimeSpan.Zero),
            fact.Data.RetiredAt
        );
    }

    [TestMethod]
    public async Task HandleAsync_FactOfTheContract_HasEverythingAboutIt()
    {
        WebhookHandleResult<TiltifyWebhookEvent> result = await HandleAsync(
            """
            {
              "meta": { "id": "d-1", "event_type": "public:direct:fact_updated" },
              "data": {
                "id": "f-1", "name": "Weekend", "supporting_type": "invite_only", "has_schedule": true,
                "user": { "id": "u-1", "username": "Sam", "url": "https://tiltify.com/@sam", "avatar": { "src": "https://tiltify.com/images/example.jpg", "alt": null, "width": 200, "height": 200 }, "social": { "twitch": "sam", "youtube": null } },
                "team": null, "avatar": null, "directed_funds": null,
                "livestream": { "channel": "sam", "type": "twitch" },
                "parent_facts": [ { "id": "c-1", "name": "Charity", "usage_type": "cause" }, { "id": "e-1", "name": "Marathon", "usage_type": "fundraising_event_activation" } ],
                "goal": { "currency": "USD", "value": "1182.32" },
                "starts_at": "2026-12-17", "ends_at": "2026-12-20T00:00:00Z", "start_supporting_at": "2026-12-17T21:22:54.223534Z"
              }
            }
            """
        );

        TiltifyFact fact = Assert
            .IsInstanceOfType<TiltifyFactWebhookEvent>(result.Event, result.FailureReason)
            .Data;
        Assert.AreEqual(TiltifySupportingType.InviteOnly, fact.SupportingType);
        Assert.IsNotNull(fact.User);
        Assert.AreEqual("Sam", fact.User.Username);
        Assert.IsNotNull(fact.User.Avatar);
        Assert.AreEqual(200, fact.User.Avatar.Width);
        Assert.IsNotNull(fact.Livestream);
        Assert.AreEqual("sam", fact.Livestream.Channel);
        Assert.AreSequenceEqual(
            [TiltifyFactType.Cause, TiltifyFactType.FundraisingEventActivation],
            fact.ParentFacts.Select(static parent => parent.Type ?? TiltifyFactType.Unknown)
        );
        Assert.IsNotNull(fact.Goal);
        Assert.AreEqual(1182.32m, fact.Goal.Value);
        Assert.AreEqual(new DateOnly(2026, 12, 17), fact.StartsOn);
        Assert.AreEqual(new DateOnly(2026, 12, 20), fact.EndsOn);
    }

    [TestMethod]
    public async Task HandleAsync_RelayedDonation_NamesItsKeyAndPayment()
    {
        WebhookHandleResult<TiltifyWebhookEvent> result = await HandleAsync(
            """
            {
              "data": {
                "id": "don-2", "amount": { "currency": "USD", "value": "20.00" }, "payment_status": "cancelled",
                "is_match": false, "reward_claims": null,
                "donation_matches": [ { "id": "m-1", "match_type": "amount", "matched_by": "Big Donor", "pledged_amount": { "currency": "USD", "value": "500" }, "active": true } ],
                "facts": [ { "id": "f-1", "name": "My Campaign", "usage_type": "campaign" } ]
              },
              "meta": {
                "event_type": "private:relay:donation_updated", "id": "d-1", "relay_id": "relay-1",
                "relay_key_id": "order-7", "relay_metadata": "blue"
              }
            }
            """
        );

        TiltifyDonationWebhookEvent donation = Assert.IsInstanceOfType<TiltifyDonationWebhookEvent>(
            result.Event,
            result.FailureReason
        );
        Assert.AreEqual(TiltifyWebhookEventNames.PrivateRelayDonationUpdated, donation.EventName);
        Assert.IsFalse(donation.IsDirect);
        Assert.IsTrue(donation.IsPrivate);
        Assert.AreEqual("relay-1", donation.Meta.RelayId);
        Assert.AreEqual("order-7", donation.Meta.RelayKeyId);
        Assert.AreEqual("blue", donation.Meta.RelayMetadata);
        Assert.AreEqual(TiltifyPaymentStatus.Cancelled, donation.Data.PaymentStatus);
        Assert.IsEmpty(donation.Data.RewardClaims);
        TiltifyDonationMatch match = Assert.ContainsSingle(donation.Data.DonationMatches);
        Assert.AreEqual(TiltifyMatchType.Amount, match.MatchType);
        Assert.IsNotNull(match.PledgedAmount);
        Assert.AreEqual(500m, match.PledgedAmount.Value);
        Assert.AreEqual(TiltifyFactType.Campaign, Assert.ContainsSingle(donation.Data.Facts).Type);
    }

    // https://developers.tiltify.com/docs/webhooks/receiving-webhooks/verifying
    [TestMethod]
    public async Task HandleAsync_DocumentedExample_HasTheDocumentedSignature()
    {
        const string Body =
            """{"data":{"amount":{"currency":"USD","value":"82.95"},"campaign_id":"a4fd5207-bd9f-4712-920a-85f8d92cf4e6","completed_at":"2023-04-18T16:48:26.510702Z","created_at":"2023-04-18T03:36:36.510717Z","donor_comment":"Rerum quo necessitatibus voluptas provident ad molestiae ipsam.","donor_name":"Jirachi","fundraising_event_id":null,"id":"dfa25dcc-2026-4320-a5b7-5da076efeb05","legacy_id":0,"poll_id":null,"poll_option_id":null,"reward_id":null,"sustained":false,"target_id":null,"team_event_id":null},"meta":{"attempted_at":"2023-04-18T16:49:00.617031Z","event_type":"public:direct:donation_updated","generated_at":"2023-04-18T16:48:59.510758Z","id":"d8768e26-1092-4f4c-a829-a2698cd19664","subscription_source_id":"00000000-0000-0000-0000-000000000000","subscription_source_type":"test"}}""";

        WebhookHandleResult<TiltifyWebhookEvent> result = await HandleAsync(
            Body,
            SentAt,
            "4OSwlhTt0EcrlSQFlqgE18FOtT+EKX4qTJdJeC8oV/o=",
            "13c3b68914487acd1c68d85857ee1cfc308f15510f2d8e71273ee0f8a42d9d00"
        );

        Assert.IsTrue(result.IsAuthenticated, result.FailureReason);
        TiltifyDonationWebhookEvent donation = Assert.IsInstanceOfType<TiltifyDonationWebhookEvent>(
            result.Event
        );
        Assert.IsNotNull(donation.Data.Amount);
        Assert.AreEqual(82.95m, donation.Data.Amount.Value);
        Assert.AreEqual("82.95 USD", donation.Data.Amount.ToString());
        Assert.AreEqual("test", donation.Meta.SubscriptionSourceType);
    }

    [TestMethod]
    public async Task HandleAsync_UnknownEvent_KeepsItsData()
    {
        WebhookHandleResult<TiltifyWebhookEvent> result = await HandleAsync(
            """{ "meta": { "id": "d-1", "event_type": "public:direct:reward_claimed" }, "data": { "reward_id": "rew-1" } }"""
        );

        Assert.IsTrue(result.IsAuthenticated);
        Assert.IsFalse(result.IsKnownEvent);
        TiltifyUnknownWebhookEvent unknown = Assert.IsInstanceOfType<TiltifyUnknownWebhookEvent>(
            result.Event
        );
        Assert.AreEqual("public:direct:reward_claimed", unknown.EventName);
        Assert.AreEqual("rew-1", unknown.RawData.GetProperty("reward_id").GetString());
    }

    [TestMethod]
    public async Task HandleAsync_WrongSignature_Returns401()
    {
        WebhookHandleResult<TiltifyWebhookEvent> result = await HandleAsync(
            Donation,
            signature: "invalid-signature"
        );

        Assert.AreEqual(401, result.Response.StatusCode);
        Assert.IsFalse(result.IsAuthenticated);
        Assert.IsNull(result.Event);
    }

    [TestMethod]
    [DataRow("not-json-at-all")]
    [DataRow("{}")]
    [DataRow("null")]
    [DataRow(
        """{ "meta": { "id": "d-1", "id": "d-2", "event_type": "public:direct:new" }, "data": {} }"""
    )]
    [DataRow(
        """{ "meta": { "id": "d-1", "event_type": "public:direct:donation_updated" }, "data": null }"""
    )]
    [DataRow(
        """{ "meta": { "id": "d-1", "event_type": "public:direct:donation_updated" }, "data": { "amount": 5 } }"""
    )]
    public async Task HandleAsync_UnreadablePayload_IsTakenWithTheReason(string body)
    {
        WebhookHandleResult<TiltifyWebhookEvent> result = await HandleAsync(body);

        Assert.AreEqual(200, result.Response.StatusCode);
        Assert.IsTrue(result.IsAuthenticated);
        Assert.IsNull(result.Event);
        Assert.IsNotNull(result.FailureReason);
    }

    [TestMethod]
    [DataRow("2023-04-18T16:39:00Z")]
    [DataRow("2023-04-18T16:59:00Z")]
    [DataRow("yesterday")]
    public async Task HandleAsync_SignedAtAnotherTime_Returns401(string sentAt)
    {
        WebhookHandleResult<TiltifyWebhookEvent> result = await HandleAsync(
            Donation,
            sentAt: sentAt
        );

        Assert.AreEqual(401, result.Response.StatusCode);
        Assert.IsFalse(result.IsAuthenticated);
    }

    [TestMethod]
    public async Task HandleAsync_AgeCheckOff_AcceptsOldDeliveries()
    {
        WebhookHandleResult<TiltifyWebhookEvent> result = await HandleAsync(
            Donation,
            sentAt: "2020-01-01T00:00:00Z",
            maxAge: null
        );

        Assert.AreEqual(200, result.Response.StatusCode);
    }

    private Task<WebhookHandleResult<TiltifyWebhookEvent>> HandleAsync(
        string body,
        string sentAt = SentAt,
        string? signature = null,
        string secret = Secret
    ) => HandleAsync(body, sentAt, TimeSpan.FromMinutes(5), signature, secret);

    private Task<WebhookHandleResult<TiltifyWebhookEvent>> HandleAsync(
        string body,
        string sentAt,
        TimeSpan? maxAge,
        string? signature = null,
        string secret = Secret
    )
    {
        signature ??= Convert.ToBase64String(
            HMACSHA256.HashData(
                Encoding.UTF8.GetBytes(secret),
                Encoding.UTF8.GetBytes($"{sentAt}.{body}")
            )
        );
        WebhookRequest request = new()
        {
            Method = "POST",
            Path = "/webhooks/tiltify",
            ContentType = "application/json",
            Body = Encoding.UTF8.GetBytes(body),
            Headers = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
            {
                [TiltifyWebhookHeaders.Timestamp] = [sentAt],
                [TiltifyWebhookHeaders.Signature] = [signature],
            },
        };
        TiltifyWebhookOptions options = new() { SigningSecret = secret, MaxTimestampAge = maxAge };
        return new TiltifyWebhookHandler(new FixedTime()).HandleAsync(
            request,
            options,
            testContext.CancellationToken
        );
    }

    private sealed class FixedTime : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2023, 4, 18, 16, 49, 5, TimeSpan.Zero);
    }
}
