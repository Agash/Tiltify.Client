using System.Text.Json.Serialization;
using Tiltify.Client.Authentication;
using Tiltify.Client.Internal;
using Tiltify.Client.Models;

namespace Tiltify.Client.Serialization;

/// <summary>How tokens and webhook deliveries are read, without reflection.</summary>
// A repeated key fails: another reader of the same signed body could take the other value.
[JsonSourceGenerationOptions(
    AllowDuplicateProperties = false,
    Converters = [typeof(LenientEnumConverter<TiltifyFactStatus>)],
    RespectNullableAnnotations = true,
    RespectRequiredConstructorParameters = true
)]
[JsonSerializable(typeof(TiltifyTokenAnswer))]
[JsonSerializable(typeof(TiltifyWebhookEnvelope))]
[JsonSerializable(typeof(TiltifyDonation))]
[JsonSerializable(typeof(TiltifyFact))]
internal sealed partial class TiltifyJsonContext : JsonSerializerContext;
