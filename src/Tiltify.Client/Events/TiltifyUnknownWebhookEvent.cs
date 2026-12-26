using System.Text.Json;
using Tiltify.Client.Models;

namespace Tiltify.Client.Events;

/// <summary>An event of a type this library does not know.</summary>
/// <param name="Meta">The delivery's <c>meta</c> block.</param>
/// <param name="RawData">The delivery's <c>data</c>.</param>
public sealed record TiltifyUnknownWebhookEvent(TiltifyWebhookMeta Meta, JsonElement RawData)
    : TiltifyWebhookEvent(Meta);
