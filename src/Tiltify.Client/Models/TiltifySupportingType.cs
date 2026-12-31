namespace Tiltify.Client.Models;

/// <summary>Who may support a fact with a campaign of their own.</summary>
public enum TiltifySupportingType
{
    /// <summary>A value this version does not know.</summary>
    Unknown,

    /// <summary>Nobody.</summary>
    None,

    /// <summary>Everyone.</summary>
    Public,

    /// <summary>Only some, in private.</summary>
    Private,

    /// <summary>Those who were invited.</summary>
    InviteOnly,
}
