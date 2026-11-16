using Gims.Core.Policy.ValueObjects;

namespace Gims.Core.Policy.Entities.Policy;

public sealed class PolicyVersion
{
    private PolicyVersion() { } // EF

    public Guid Id { get; private set; } = Guid.NewGuid();
    public int VersionNumber { get; private set; }
    public DateTime EffectiveFrom { get; private set; }
    public DateTime EffectiveTo { get; private set; }
    public Guid CreatedByEndorsementId { get; private set; }
    public PolicySnapshot Snapshot { get; private set; }

    private readonly List<Gims.Core.Policy.Entities.Risk.RiskItem> _risks = new();
    public IReadOnlyList<Gims.Core.Policy.Entities.Risk.RiskItem> Risks => _risks;

    public PolicyVersion(
        int versionNumber,
        DateTime from,
        DateTime to,
        Guid createdByEndorsementId,
        PolicySnapshot snapshot,
        IEnumerable<Gims.Core.Policy.Entities.Risk. RiskItem> risks)
    {
        if (versionNumber <= 0)
            throw new ArgumentOutOfRangeException(nameof(versionNumber));

        _ = PolicyTerm.Create(from, to);

        VersionNumber = versionNumber;
        EffectiveFrom = from;
        EffectiveTo = to;
        CreatedByEndorsementId = createdByEndorsementId;
        Snapshot = snapshot ?? throw new ArgumentNullException(nameof(snapshot));

        if (risks == null)
            throw new ArgumentNullException(nameof(risks));
        _risks.AddRange(risks);
    }

    public void SetEndDate(DateTime newEndDate)
    {
        if (newEndDate < EffectiveFrom)
            throw new InvalidOperationException("Invalid end date.");
        EffectiveTo = newEndDate;
    }
    public void CreateNextVersion()
    {

    }
}
