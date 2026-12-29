namespace Tiltify.Client.Models;

/// <summary>How far a fact is.</summary>
public enum TiltifyFactStatus
{
    /// <summary>A value this version does not know.</summary>
    Unknown,

    /// <summary>It is not yet visible or taking donations.</summary>
    Unpublished,

    /// <summary>It is live and taking donations.</summary>
    Published,

    /// <summary>It ended.</summary>
    Retired,
}
