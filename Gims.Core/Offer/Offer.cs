using Gims.Core.Offer.Enums;

namespace Gims.Core.Offer;

public sealed class Offer
{
    private Offer()
    {
    }

    public Guid OfferId { get; private set; }

    public string OfferNumber { get; private set; } = string.Empty;

    public Guid RequestId { get; private set; }

    public OfferStatus Status { get; private set; }

    public OfferReason Reason { get; private set; }

    public string OfferSummary { get; private set; } = string.Empty;

    public Guid? SupersedesOfferId { get; private set; }

    public DateTime OfferedOn { get; private set; }

    public bool IsIssued =>
        Status == OfferStatus.Issued;

    public bool IsAccepted =>
        Status == OfferStatus.Accepted;

    public bool IsDeclined =>
        Status == OfferStatus.Declined;

    public bool IsSuperseded =>
        Status == OfferStatus.Superseded;

    public static Offer Create(
        string offerNumber,
        Guid requestId,
        OfferReason reason,
        string offerSummary,
        Guid? supersedesOfferId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(offerNumber);

        ArgumentException.ThrowIfNullOrWhiteSpace(offerSummary);

        ArgumentOutOfRangeException.ThrowIfEqual(
            requestId,
            Guid.Empty);

        return new Offer
        {
            OfferId = Guid.NewGuid(),
            OfferNumber = offerNumber,
            RequestId = requestId,
            Reason = reason,
            OfferSummary = offerSummary,
            SupersedesOfferId = supersedesOfferId,
            OfferedOn = DateTime.UtcNow,
            Status = OfferStatus.Draft
        };
    }

    public void Issue()
    {
        if (Status != OfferStatus.Draft)
        {
            throw new InvalidOperationException(
                $"Cannot transition from {Status} to Issued.");
        }

        Status = OfferStatus.Issued;
    }

    public void Accept()
    {
        if (Status != OfferStatus.Issued)
        {
            throw new InvalidOperationException(
                $"Cannot transition from {Status} to Accepted.");
        }

        Status = OfferStatus.Accepted;
    }

    public void Decline()
    {
        if (Status != OfferStatus.Issued)
        {
            throw new InvalidOperationException(
                $"Cannot transition from {Status} to Declined.");
        }

        Status = OfferStatus.Declined;
    }

    public void Supersede()
    {
        if (Status != OfferStatus.Issued)
        {
            throw new InvalidOperationException(
                $"Cannot transition from {Status} to Superseded.");
        }

        Status = OfferStatus.Superseded;
    }

    public void UpdateSummary(string offerSummary)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(offerSummary);

        if (Status != OfferStatus.Draft)
        {
            throw new InvalidOperationException(
                "Only a draft offer may be modified.");
        }

        OfferSummary = offerSummary;
    }
}