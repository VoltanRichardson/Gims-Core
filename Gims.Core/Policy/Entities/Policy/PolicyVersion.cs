using Gims.Core.Policy.ValuObjects;

namespace Gims.Core.Policy.Entities.Policy;

public sealed class PolicyVersion
{
    public Guid Id { get; } = Guid.NewGuid();

    public int VersionNumber { get; }
    public DateOnly EffectiveFrom { get; }
    public DateOnly EffectiveTo { get; }

    public Guid CreatedByEndorsementId { get; }

    public PolicySnapshot Snapshot { get; }

    public PolicyVersion(
        int versionNumber,
        DateOnly from,
        DateOnly to,
        Guid createdByEndorsementId,
        PolicySnapshot snapshot)
    {
        if (versionNumber <= 0)
            throw new ArgumentOutOfRangeException(nameof(versionNumber));

        _ = PolicyTerm.Create(from, to);

        VersionNumber = versionNumber;
        EffectiveFrom = from;
        EffectiveTo = to;
        CreatedByEndorsementId = createdByEndorsementId;
        Snapshot = snapshot ?? throw new ArgumentNullException(nameof(snapshot));
    }
}