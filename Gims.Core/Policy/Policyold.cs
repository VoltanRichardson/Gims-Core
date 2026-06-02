 using Gims.Core.Policy.Entities;
using Gims.Core.Policy.Entities.Policy;
using Gims.Core.Policy.Entities.PolicyEndorsement;
using Gims.Core.Policy.Enums;
using Gims.Core.Policy.ValuObjects;

namespace Gims.Core.Policy;

public partial class Policyold
{
    public Guid PolicyId { get; private set; }
    public PolicyNumber PolicyNumber { get; private set; }
    public PolicyPeriod PolicyPeriod { get; private set; }

    private readonly List<InsureItemGroup> _itemGroups = new();
    public IReadOnlyCollection<InsureItemGroup> ItemGroups => _itemGroups;

    private Policyold() { } // EF
    public Policyold(PolicyNumber number, PolicyPeriod period)
    {
        PolicyId = Guid.NewGuid();
        PolicyNumber = number;
        PolicyPeriod = period;
    }
    // Phase 2 fields
    public Endorsement? ActiveEndorsement { get; private set; }

    private readonly List<PolicyVersion> _versions = new();
    public IReadOnlyCollection<PolicyVersion> Versions => _versions;

    public Guid? CurrentVersionId { get; private set; }

    public Endorsement CreateEndorsement(
    EndorsementCategory category,
    DateOnly requestedEffectiveDate,
    string reason)
    {
        if (ActiveEndorsement != null && ActiveEndorsement.IsPending)
            throw new InvalidOperationException("Only one Draft/Approved endorsement may exist at a time.");

        ActiveEndorsement = new Endorsement(category, requestedEffectiveDate, reason);
        return ActiveEndorsement;
    }

    public void ApproveActiveEndorsement()
    {
        if (ActiveEndorsement == null)
            throw new InvalidOperationException("No active endorsement.");

        ActiveEndorsement.Approve();
    }

    public PolicyVersion MakeActiveEndorsementEffective(
        Func<Policyold, Endorsement, PolicyVersion> buildNextVersion)
    {
        if (ActiveEndorsement == null)
            throw new InvalidOperationException("No active endorsement.");

        if (ActiveEndorsement.State != EndorsementState.Approved)
            throw new InvalidOperationException("Endorsement must be Approved before becoming Effective.");

        // ✅ Build version FIRST
        var next = buildNextVersion(this, ActiveEndorsement);

        // ✅ Validate policy term consistency
        _ = PolicyTerm.Create(next.EffectiveFrom, next.EffectiveTo);

        // ✅ Mark effective AFTER snapshot/version ready
        ActiveEndorsement.MakeEffective();

        _versions.Add(next);
        CurrentVersionId = next.Id;

        // ✅ Clear working endorsement
        ActiveEndorsement = null;

        return next;
    }
}
