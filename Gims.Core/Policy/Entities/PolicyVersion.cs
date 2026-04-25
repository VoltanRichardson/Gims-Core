using Gims.Core.Policy.ValuObjects;

namespace Gims.Core.Policy.Entities;

public sealed class PolicyVersion
{
    public Guid Id { get; } = Guid.NewGuid();
    public int VersionNumber { get; }
    public DateOnly EffectiveFrom { get; }
    public DateOnly EffectiveTo { get; }
    public Guid CreatedByEndorsementId { get; }

    public PolicyVersion(int versionNumber, DateOnly from, DateOnly to, Guid createdByEndorsementId)
    {
        if (versionNumber <= 0) throw new ArgumentOutOfRangeException(nameof(versionNumber));
        _ = PolicyTerm.Create(from, to); // enforces one-year rule
        VersionNumber = versionNumber;
        EffectiveFrom = from;
        EffectiveTo = to;
        CreatedByEndorsementId = createdByEndorsementId;
    }
}