using Gims.Core.Policy.Entities.Policy;
using Gims.Core.Policy.Entities.PolicyEndorsement;

using Gims.Core.Policy.Enums;
using PolicyEntity = Gims.Core.Policy.Entities.Policy.Policy;

namespace Gims.Core.Policy.Services;

public sealed class ReinstatementWorkflow
{
    private readonly PolicyVersionBuilder _versionBuilder;

    public ReinstatementWorkflow(PolicyVersionBuilder versionBuilder)
    {
        _versionBuilder = versionBuilder;
    }

    // ------------------------------------------------------------
    // Start Reinstatement (Create Draft)
    // ------------------------------------------------------------
    public Endorsement StartReinstatement(
        PolicyEntity policy,
        DateTime reinstatementDate,
        string reason)
    {
        if (policy == null)
            throw new ArgumentNullException(nameof(policy));

        return policy.CreateEndorsement(
            EndorsementCategory.Reinstatement,
            EndorsementType.Reinstatement,
            reinstatementDate,
            reason);
    }

    // ------------------------------------------------------------
    // Approve Reinstatement
    // ------------------------------------------------------------
    public void ApproveReinstatement(PolicyEntity policy, Guid endorsementId)
    {
        if (policy == null)
            throw new ArgumentNullException(nameof(policy));

        policy.ApproveEndorsement(endorsementId);
    }

    // ------------------------------------------------------------
    // Apply Reinstatement → Snapshot + Version
    // ------------------------------------------------------------
    public PolicyVersion ApplyReinstatement(PolicyEntity policy, Guid endorsementId)
    {
        if (policy == null)
            throw new ArgumentNullException(nameof(policy));

        var endorsement = policy.GetEndorsement(endorsementId);

        // Build snapshot from current policy (meta-only)
        var snapshot = policy.CreateSnapshot();

        // Build new version using staged risks inside the endorsement
        var version = _versionBuilder.CreateVersion(policy, endorsement, snapshot);

        // Attach version to policy
        policy.AddVersion(version);

        // Mark endorsement effective
        endorsement.MakeEffective();

        return version;
    }
}
