namespace Gims.Core.Proposal.Enum;

/// <summary>
/// Represents the lifecycle states of a Proposal.
/// </summary>
/// <remarks>
/// A Proposal begins in Draft status and may be
/// Issued, Accepted, Declined, Withdrawn, or Expired.
/// </remarks>
public enum ProposalStatus
{
    /// <summary>
    /// Proposal is being prepared and has not yet been issued.
    /// </summary>
    Draft = 1,

    /// <summary>
    /// Proposal has been formally presented for acceptance.
    /// </summary>
    Issued = 2,

    /// <summary>
    /// Proposal has been accepted.
    /// </summary>
    Accepted = 3,

    /// <summary>
    /// Proposal has been declined.
    /// </summary>
    Declined = 4,

    /// <summary>
    /// Proposal has been withdrawn before acceptance.
    /// </summary>
    Withdrawn = 5,

    /// <summary>
    /// Proposal validity period has elapsed.
    /// </summary>
    Expired = 6
}