using Tiltify.Client.Models;

namespace Tiltify.Client.Events;

/// <summary>A fact's details or amount raised changed.</summary>
/// <param name="Meta">The delivery's <c>meta</c> block.</param>
/// <param name="Data">The fact: a campaign, a team campaign or a fundraising event.</param>
public sealed record TiltifyFactWebhookEvent(TiltifyWebhookMeta Meta, TiltifyFact Data)
    : TiltifyWebhookEvent(Meta);
