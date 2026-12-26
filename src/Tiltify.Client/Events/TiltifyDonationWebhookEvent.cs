using Tiltify.Client.Models;

namespace Tiltify.Client.Events;

/// <summary>A donation was made, moderated or refunded.</summary>
/// <param name="Meta">The delivery's <c>meta</c> block.</param>
/// <param name="Data">The donation.</param>
public sealed record TiltifyDonationWebhookEvent(TiltifyWebhookMeta Meta, TiltifyDonation Data)
    : TiltifyWebhookEvent(Meta);
