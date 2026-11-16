using Gims.Core.Proposal.Enum;

namespace Gims.Core.Proposal;

/// <summary>
/// Represents a contract candidate generated from an Offer.
/// </summary>
/// <remarks>
/// A Proposal is the formal position presented for acceptance.
/// An accepted Proposal may later result in a Policy,
/// Policy Version, or Endorsement.
/// </remarks>
public sealed class Proposal
{
    private Proposal()
    {
    }

    /// <summary>
    /// Unique identifier of the Proposal.
    /// </summary>
    public Guid ProposalId { get; private set; }

    /// <summary>
    /// Business identifier of the Proposal.
    /// </summary>
    public string ProposalNumber { get; private set; } = string.Empty;

    /// <summary>
    /// Identifier of the Offer that generated this Proposal.
    /// </summary>
    public Guid OfferId { get; private set; }

    /// <summary>
    /// Current lifecycle status of the Proposal.
    /// </summary>
    public ProposalStatus Status { get; private set; }

    /// <summary>
    /// Summary of the proposed contractual position.
    /// </summary>
    public string ProposalSummary { get; private set; } = string.Empty;

    /// <summary>
    /// Date and time the Proposal was created.
    /// </summary>
    public DateTime CreatedOn { get; private set; }

    /// <summary>
    /// Date and time the Proposal was issued.
    /// </summary>
    public DateTime? IssuedOn { get; private set; }

    /// <summary>
    /// Date and time the Proposal was accepted.
    /// </summary>
    public DateTime? AcceptedOn { get; private set; }

    /// <summary>
    /// Indicates whether the Proposal has been issued.
    /// </summary>
    public bool IsIssued =>
        Status == ProposalStatus.Issued;

    /// <summary>
    /// Indicates whether the Proposal has been accepted.
    /// </summary>
    public bool IsAccepted =>
        Status == ProposalStatus.Accepted;

    /// <summary>
    /// Indicates whether the Proposal has been declined.
    /// </summary>
    public bool IsDeclined =>
        Status == ProposalStatus.Declined;

    /// <summary>
    /// Indicates whether the Proposal has been withdrawn.
    /// </summary>
    public bool IsWithdrawn =>
        Status == ProposalStatus.Withdrawn;

    /// <summary>
    /// Indicates whether the Proposal has expired.
    /// </summary>
    public bool IsExpired =>
        Status == ProposalStatus.Expired;

    /// <summary>
    /// Creates a new Proposal in Draft status.
    /// </summary>
    /// <param name="proposalNumber">
    /// Business identifier of the Proposal.
    /// </param>
    /// <param name="offerId">
    /// Identifier of the originating Offer.
    /// </param>
    /// <param name="proposalSummary">
    /// Summary describing the Proposal.
    /// </param>
    /// <returns>
    /// A new Draft Proposal.
    /// </returns>
    public static Proposal Create(
        string proposalNumber,
        Guid offerId,
        string proposalSummary)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(proposalNumber);

        ArgumentException.ThrowIfNullOrWhiteSpace(proposalSummary);

        ArgumentOutOfRangeException.ThrowIfEqual(
            offerId,
            Guid.Empty);

        return new Proposal
        {
            ProposalId = Guid.NewGuid(),
            ProposalNumber = proposalNumber,
            OfferId = offerId,
            ProposalSummary = proposalSummary,
            CreatedOn = DateTime.UtcNow,
            Status = ProposalStatus.Draft
        };
    }

    /// <summary>
    /// Issues the Proposal.
    /// </summary>
    public void Issue()
    {
        if (Status != ProposalStatus.Draft)
        {
            throw new InvalidOperationException(
                $"Cannot transition from {Status} to Issued.");
        }

        Status = ProposalStatus.Issued;
        IssuedOn = DateTime.UtcNow;
    }

    /// <summary>
    /// Accepts the Proposal.
    /// </summary>
    public void Accept()
    {
        if (Status != ProposalStatus.Issued)
        {
            throw new InvalidOperationException(
                $"Cannot transition from {Status} to Accepted.");
        }

        Status = ProposalStatus.Accepted;
        AcceptedOn = DateTime.UtcNow;
    }

    /// <summary>
    /// Declines the Proposal.
    /// </summary>
    public void Decline()
    {
        if (Status != ProposalStatus.Issued)
        {
            throw new InvalidOperationException(
                $"Cannot transition from {Status} to Declined.");
        }

        Status = ProposalStatus.Declined;
    }

    /// <summary>
    /// Withdraws the Proposal.
    /// </summary>
    public void Withdraw()
    {
        if (Status != ProposalStatus.Issued)
        {
            throw new InvalidOperationException(
                $"Cannot transition from {Status} to Withdrawn.");
        }

        Status = ProposalStatus.Withdrawn;
    }

    /// <summary>
    /// Expires the Proposal.
    /// </summary>
    public void Expire()
    {
        if (Status != ProposalStatus.Issued)
        {
            throw new InvalidOperationException(
                $"Cannot transition from {Status} to Expired.");
        }

        Status = ProposalStatus.Expired;
    }

    /// <summary>
    /// Updates the Proposal summary.
    /// </summary>
    /// <param name="proposalSummary">
    /// Updated Proposal summary.
    /// </param>
    public void UpdateSummary(string proposalSummary)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(proposalSummary);

        if (Status != ProposalStatus.Draft)
        {
            throw new InvalidOperationException(
                "Only a draft proposal may be modified.");
        }

        ProposalSummary = proposalSummary;
    }
}