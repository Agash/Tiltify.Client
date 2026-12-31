using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Agash.Webhook.Abstractions;
using Tiltify.Client.Events;
using Tiltify.Client.Internal;
using Tiltify.Client.Options;
using Tiltify.Client.Serialization;

namespace Tiltify.Client.Webhooks;

/// <summary>
/// Reads Tiltify's v5 webhook deliveries: checks the signature and its age and turns the payload into a typed event.
/// The handler keeps no state, so one instance serves every endpoint.
/// </summary>
/// <param name="timeProvider">The clock a delivery's age is measured with.</param>
public sealed class TiltifyWebhookHandler(TimeProvider timeProvider)
    : WebhookHandler<TiltifyWebhookEvent, TiltifyWebhookOptions>
{
    private readonly TimeProvider _time = timeProvider
        ?? throw new ArgumentNullException(nameof(timeProvider));

    /// <inheritdoc/>
    protected override Task<WebhookHandleResult<TiltifyWebhookEvent>> HandleDeliveryAsync(
        WebhookRequest request,
        TiltifyWebhookOptions options,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(options);
        string? timestamp = request.GetFirstHeaderValue(TiltifyWebhookHeaders.Timestamp);
        if (
            !WebhookSignature.IsBase64Hmac(
                HashAlgorithmName.SHA256,
                options.SigningSecret,
                request.GetFirstHeaderValue(TiltifyWebhookHeaders.Signature),
                Encoding.UTF8.GetBytes($"{timestamp}."),
                request.Body
            )
        )
        {
            return Task.FromResult(
                Unauthorized(
                    $"The signature in '{TiltifyWebhookHeaders.Signature}' is missing or does not match."
                )
            );
        }

        // Tiltify asks receivers to refuse old deliveries, so a captured one cannot be sent again later.
        return Task.FromResult(
            options.MaxTimestampAge is { } maximum && !IsRecent(timestamp, maximum)
                ? Unauthorized(
                    $"The time in '{TiltifyWebhookHeaders.Timestamp}', '{timestamp}', is not within {maximum} of now."
                )
                : Read(request.Body)
        );
    }

    private static WebhookHandleResult<TiltifyWebhookEvent> Unauthorized(string reason) =>
        WebhookHandleResult.Rejected<TiltifyWebhookEvent>((int)HttpStatusCode.Unauthorized, reason);

    private static WebhookHandleResult<TiltifyWebhookEvent> Read(ReadOnlyMemory<byte> body)
    {
        string eventType = "delivery";
        try
        {
            TiltifyWebhookEnvelope envelope = Required(
                JsonSerializer.Deserialize(
                    body.Span,
                    TiltifyJsonContext.Default.TiltifyWebhookEnvelope
                )
            );
            eventType = envelope.Meta.EventType;
            TiltifyWebhookEvent webhookEvent = EventOf(envelope);
            return WebhookHandleResult.Accepted(
                webhookEvent,
                isKnownEvent: webhookEvent is not TiltifyUnknownWebhookEvent
            );
        }
        catch (JsonException ex)
        {
            // Tiltify deactivates an endpoint that refuses one delivery thirteen times. The same payload would not be
            // readable later, so it is taken and only the reason is kept.
            return WebhookHandleResult.Unread<TiltifyWebhookEvent>(
                $"The payload of '{eventType}' could not be read: {ex.Message}",
                statusCode: (int)HttpStatusCode.OK
            );
        }
    }

    private static TiltifyWebhookEvent EventOf(TiltifyWebhookEnvelope envelope) =>
        envelope.Meta.EventType.Split(':') switch
        {
            [_, _, "donation_updated"] => new TiltifyDonationWebhookEvent(
                envelope.Meta,
                DataOf(envelope, TiltifyJsonContext.Default.TiltifyDonation)
            ),
            [_, _, "fact_updated"] => new TiltifyFactWebhookEvent(
                envelope.Meta,
                DataOf(envelope, TiltifyJsonContext.Default.TiltifyFact)
            ),
            _ => new TiltifyUnknownWebhookEvent(envelope.Meta, envelope.Data),
        };

    private static T DataOf<T>(TiltifyWebhookEnvelope envelope, JsonTypeInfo<T> typeInfo)
        where T : class => Required(envelope.Data.Deserialize(typeInfo));

    private static T Required<T>(T? value)
        where T : class => value ?? throw new JsonException("It is null.");

    private bool IsRecent(string? timestamp, TimeSpan maximum) =>
        DateTimeOffset.TryParse(
            timestamp,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal,
            out DateTimeOffset sentAt
        )
        && (_time.GetUtcNow() - sentAt).Duration() <= maximum;
}
