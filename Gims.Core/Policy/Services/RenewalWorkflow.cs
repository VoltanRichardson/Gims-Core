using Gims.Core.Policy.Entities.PolicyEndorsement;
using Gims.Core.Policy.Enums;
using PolicyEntity = Gims.Core.Policy.Entities.Policy.Policy;

namespace Gims.Core.Policy.Services;

public sealed class RenewalWorkflow
{
    private readonly SnapshotBuilder _snapshotBuilder;

    public RenewalWorkflow(SnapshotBuilder snapshotBuilder)
    {
        _snapshotBuilder = snapshotBuilder;
    }

    // Create draft renewal endorsement
    public Endorsement StartRenewal(
        PolicyEntity policy,
        DateTime renewalEffectiveDate,
        string reason)
    {
        if (policy == null)
            throw new ArgumentNullException(nameof(policy));

        return policy.CreateEndorsement(
            EndorsementCategory.Renewal,
            EndorsementType.Renewal,
            renewalEffectiveDate,
            reason);
    }

    // Approve renewal endorsement
    public void ApproveRenewal(PolicyEntity policy, Guid endorsementId)
    {
        if (policy == null)
            throw new ArgumentNullException(nameof(policy));

        policy.ApproveEndorsement(endorsementId);
    }

    // Apply renewal → full snapshot + new version
    //public PolicyVersion ApplyRenewal(PolicyEntity policy, Guid endorsementId)
    //{
    //    if (policy == null)
    //        throw new ArgumentNullException(nameof(policy));

    //    var snapshot = _snapshotBuilder.BuildSnapshot(policy);
    //    return policy.ApplyEndorsement(endorsementId, snapshot);
    //}
}
