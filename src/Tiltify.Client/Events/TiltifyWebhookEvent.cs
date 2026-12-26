using Tiltify.Client.Models;

namespace Tiltify.Client.Events;

/// <summary>What every Tiltify delivery carries.</summary>
/// <param name="Meta">The delivery's <c>meta</c> block.</param>
public closed record TiltifyWebhookEvent(TiltifyWebhookMeta Meta)
{
    /// <summary>Gets the delivery's id; a repeated delivery has the same.</summary>
    public string DeliveryId => Meta.Id;

    /// <summary>Gets the event type, one of <see cref="TiltifyWebhookEventNames"/>.</summary>
    public string EventName => Meta.EventType;

    /// <summary>Gets when Tiltify generated the event.</summary>
    public DateTimeOffset? GeneratedAt => Meta.GeneratedAt;

    /// <summary>
    /// Gets a value indicating whether the event is about the subscribed fact itself rather than one that supports it.
    /// </summary>
    public bool IsDirect => EventName.Split(':') is [_, "direct", _];

    /// <summary>
    /// Gets a value indicating whether the event carries private data, such as the donor's email.
    /// </summary>
    public bool IsPrivate => EventName.StartsWith("private:", StringComparison.Ordinal);
}
