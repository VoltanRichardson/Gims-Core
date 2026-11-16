using Gims.Core.Policy.Entities.Policy;
using Gims.Core.Policy.Entities.PolicyEndorsement;

using Gims.Core.Policy.Enums;
using Gims.Core.Policy.Finance;
using PolicyEntity = Gims.Core.Policy.Entities.Policy.Policy;

namespace Gims.Core.Policy.Services;

public sealed class CancellationWorkflow
{
    private readonly PolicyVersionBuilder _versionBuilder;

    public CancellationWorkflow(PolicyVersionBuilder versionBuilder)
    {
        _versionBuilder = versionBuilder;
    }

    // ------------------------------------------------------------
    // Start Cancellation (Create Draft)
    // ------------------------------------------------------------
    public Endorsement StartCancellation(
        PolicyEntity policy,
        DateTime cancellationDate,
        string reason)
    {
        if (policy == null)
            throw new ArgumentNullException(nameof(policy));

        return policy.CreateEndorsement(
            EndorsementCategory.Cancellation,
            EndorsementType.Cancellation,
            cancellationDate,
            reason);
    }

    // ------------------------------------------------------------
    // Approve Cancellation
    // ------------------------------------------------------------
    public void ApproveCancellation(PolicyEntity policy, Guid endorsementId)
    {
        if (policy == null)
            throw new ArgumentNullException(nameof(policy));

        policy.ApproveEndorsement(endorsementId);
    }

    // ------------------------------------------------------------
    // Apply Cancellation → Snapshot + Version
    // ------------------------------------------------------------
    public PolicyVersion ApplyCancellation(PolicyEntity policy, Guid endorsementId)
    {
        if (policy == null)
            throw new ArgumentNullException(nameof(policy));

        var endorsement = policy.GetEndorsement(endorsementId);

        // Cancellation snapshot: meta-only
        var snapshot = new PolicySnapshot(
            treatyVersion: null,
            allocation: null,
            financialState: FinancialState.Cancelled
        );

        // Build new version using staged risks inside the endorsement
        var version = _versionBuilder.CreateVersion(policy, endorsement, snapshot);

        // Attach version to policy
        policy.AddVersion(version);

        // Mark endorsement effective
        endorsement.MakeEffective();

        return version;
    }
}
