namespace Tiltify.Client.Models;

/// <summary>What a donation match counts.</summary>
public enum TiltifyMatchType
{
    /// <summary>A value this version does not know.</summary>
    Unknown,

    /// <summary>Every donation while it is active.</summary>
    All,

    /// <summary>Donations up to the pledged amount.</summary>
    Amount,
}
