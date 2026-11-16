using Gims.Core.Policy.Entities.Policy;
using Gims.Core.Policy.Entities.PolicyEndorsement;

using Gims.Core.Policy.Enums;
using PolicyEntity = Gims.Core.Policy.Entities.Policy.Policy;

namespace Gims.Core.Policy.Services;

public sealed class ReissueWorkflow
{
    private readonly PolicyVersionBuilder _versionBuilder;

    public ReissueWorkflow(PolicyVersionBuilder versionBuilder)
    {
        _versionBuilder = versionBuilder;
    }

    // ------------------------------------------------------------
    // Start Reissue (Create Draft)
    // ------------------------------------------------------------
    public Endorsement StartReissue(
        PolicyEntity policy,
        DateTime effectiveDate,
        string reason)
    {
        if (policy == null)
            throw new ArgumentNullException(nameof(policy));

        return policy.CreateEndorsement(
            EndorsementCategory.Reissue,
            EndorsementType.Reissue,
            effectiveDate,
            reason);
    }

    // ------------------------------------------------------------
    // Approve Reissue
    // ------------------------------------------------------------
    public void ApproveReissue(PolicyEntity policy, Guid endorsementId)
    {
        if (policy == null)
            throw new ArgumentNullException(nameof(policy));

        policy.ApproveEndorsement(endorsementId);
    }

    // ------------------------------------------------------------
    // Apply Reissue → Snapshot + Version
    // ------------------------------------------------------------
    public PolicyVersion ApplyReissue(
        PolicyEntity policy,
        Guid endorsementId,
        Action<PolicyEntity>? applyReissueChanges = null)
    {
        if (policy == null)
            throw new ArgumentNullException(nameof(policy));

        var endorsement = policy.GetEndorsement(endorsementId);

        // Apply any external changes (e.g., updating insured info)
        applyReissueChanges?.Invoke(policy);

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
