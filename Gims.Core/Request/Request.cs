using Gims.Core.Request.Enums;

namespace Gims.Core.Request;

public sealed class Request
{
    private Request()
    {
    }

    public Guid RequestId { get; private set; }

    public string RequestNumber { get; private set; } = string.Empty;

    public RequestType RequestType { get; private set; }

    public RequestStatus Status { get; private set; }

    public Guid PartyId { get; private set; }

    public Guid ProductId { get; private set; }

    public string RequestSummary { get; private set; } = string.Empty;

    public DateTime RequestedOn { get; private set; }

    public bool IsOpen =>
        Status == RequestStatus.Open;

    public bool IsClosed =>
        Status == RequestStatus.Closed;

    public bool IsWithdrawn =>
        Status == RequestStatus.Withdrawn;

    public static Request Create(
        string requestNumber,
        RequestType requestType,
        Guid partyId,
        Guid productId,
        string requestSummary)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(requestNumber);

        ArgumentException.ThrowIfNullOrWhiteSpace(requestSummary);

        ArgumentOutOfRangeException.ThrowIfEqual(
            partyId,
            Guid.Empty);

        ArgumentOutOfRangeException.ThrowIfEqual(
            productId,
            Guid.Empty);

        return new Request
        {
            RequestId = Guid.NewGuid(),
            RequestNumber = requestNumber,
            RequestType = requestType,
            PartyId = partyId,
            ProductId = productId,
            RequestSummary = requestSummary,
            RequestedOn = DateTime.UtcNow,
            Status = RequestStatus.Draft
        };
    }

    public void Open()
    {
        if (Status != RequestStatus.Draft)
        {
            throw new InvalidOperationException(
                $"Cannot transition from {Status} to Open.");
        }

        Status = RequestStatus.Open;
    }

    public void Close()
    {
        if (Status != RequestStatus.Open)
        {
            throw new InvalidOperationException(
                $"Cannot transition from {Status} to Closed.");
        }

        Status = RequestStatus.Closed;
    }

    public void Withdraw()
    {
        if (Status != RequestStatus.Open)
        {
            throw new InvalidOperationException(
                $"Cannot transition from {Status} to Withdrawn.");
        }

        Status = RequestStatus.Withdrawn;
    }

    public void UpdateSummary(string requestSummary)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(requestSummary);

        RequestSummary = requestSummary;
    }
}