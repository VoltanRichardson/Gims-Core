using Gims.Core.Claims.Enums;

namespace Gims.Core.Claims.Entities;

public sealed class ClaimHistory
{
    public Guid Id { get; private set; }

    public Guid ClaimId { get; private set; }

    public ClaimStatus FromStatus { get; private set; }
    public ClaimStatus ToStatus { get; private set; }

    public string Actor { get; private set; } = string.Empty;

    public DateTime OccurredAtUtc { get; private set; }

    public string? Notes { get; private set; }

    private ClaimHistory() { }

    public ClaimHistory(
        Guid claimId,
        ClaimStatus fromStatus,
        ClaimStatus toStatus,
        string actor,
        DateTime occurredAtUtc,
        string? notes)
    {
        Id = Guid.NewGuid();

        ClaimId = claimId;
        FromStatus = fromStatus;
        ToStatus = toStatus;
        Actor = actor;
        OccurredAtUtc = occurredAtUtc;
        Notes = notes;
    }
}
