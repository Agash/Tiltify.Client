namespace Tiltify.Client.Models;

/// <summary>The kinds of fact.</summary>
public enum TiltifyFactType
{
    /// <summary>A value this version does not know.</summary>
    Unknown,

    /// <summary>An auction.</summary>
    AuctionHouse,

    /// <summary>A user's campaign for a cause.</summary>
    Campaign,

    /// <summary>A charity.</summary>
    Cause,

    /// <summary>A cause's fundraising event.</summary>
    FundraisingEventActivation,

    /// <summary>A campaign for a person instead of a cause.</summary>
    PersonalCampaign,

    /// <summary>A team's campaign, which its members' campaigns support.</summary>
    TeamCampaign,

    /// <summary>A team's event.</summary>
    TeamEvent,
}
