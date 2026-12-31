namespace Tiltify.Client.Models;

/// <summary>How a donation's payment stands.</summary>
public enum TiltifyPaymentStatus
{
    /// <summary>A value this version does not know.</summary>
    Unknown,

    /// <summary>It is being processed.</summary>
    Pending,

    /// <summary>It was made.</summary>
    Completed,

    /// <summary>It was refunded to the donor.</summary>
    Cancelled,
}
