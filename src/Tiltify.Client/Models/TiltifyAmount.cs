using System.Globalization;
using System.Text.Json.Serialization;

namespace Tiltify.Client.Models;

/// <summary>An amount of money.</summary>
public sealed record TiltifyAmount
{
    /// <summary>Gets the amount, in whole units of <see cref="Currency"/> such as dollars. Tiltify sends it as text.</summary>
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    [JsonPropertyName("value")]
    public required decimal Value { get; init; }

    /// <summary>Gets the ISO 4217 code of the currency, for example <c>USD</c>.</summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>Returns the amount and its currency, for example <c>25.00 USD</c>.</summary>
    /// <returns>The text, the same in every culture.</returns>
    public override string ToString() =>
        string.Create(CultureInfo.InvariantCulture, $"{Value} {Currency}");
}
