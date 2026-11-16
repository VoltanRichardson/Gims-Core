using PolicyEntity = Gims.Core.Policy.Entities.Policy.Policy;
using Gims.Core.Policy.Finance;
using Gims.Core.Policy.Entities.Policy;
namespace Gims.Core.Policy.Services;

public sealed class PolicyLifecycleService
{
    private readonly PolicyVersionBuilder _versionBuilder;
    private readonly RenewalWorkflow _renewalWorkflow;
    private readonly CancellationWorkflow _cancellationWorkflow;
    private readonly ReinstatementWorkflow _reinstatementWorkflow;
    private readonly ReissueWorkflow _reissueWorkflow;

    public PolicyLifecycleService(
        PolicyVersionBuilder versionBuilder,
        RenewalWorkflow renewalWorkflow,
        CancellationWorkflow cancellationWorkflow,
        ReinstatementWorkflow reinstatementWorkflow,
        ReissueWorkflow reissueWorkflow)
    {
        _versionBuilder = versionBuilder;
        _renewalWorkflow = renewalWorkflow;
        _cancellationWorkflow = cancellationWorkflow;
        _reinstatementWorkflow = reinstatementWorkflow;
        _reissueWorkflow = reissueWorkflow;
    }

    // ---------------- Renewal ----------------

    public PolicyLifecycleResult Renew(
        PolicyEntity policy,
        DateTime effectiveDate,
        string reason)
    {
        var endorsement = _renewalWorkflow.StartRenewal(policy, effectiveDate, reason);
        _renewalWorkflow.ApproveRenewal(policy, endorsement.Id);

        var snapshot = policy.CreateSnapshot();
        var version = _versionBuilder.CreateVersion(policy, endorsement, snapshot);

        policy.AddVersion(version);
        endorsement.MakeEffective();

        return new PolicyLifecycleResult(policy, version, endorsement, snapshot);
    }

    // ---------------- Cancellation ----------------

    public PolicyLifecycleResult Cancel(
        PolicyEntity policy,
        DateTime cancellationDate,
        string reason)
    {
        var endorsement = _cancellationWorkflow.StartCancellation(policy, cancellationDate, reason);
        _cancellationWorkflow.ApproveCancellation(policy, endorsement.Id);

        var snapshot = new PolicySnapshot(
            treatyVersion: null,
            allocation: null,
            financialState: FinancialState.Cancelled
        );

        var version = _versionBuilder.CreateVersion(policy, endorsement, snapshot);

        policy.AddVersion(version);
        endorsement.MakeEffective();

        return new PolicyLifecycleResult(policy, version, endorsement, snapshot);
    }

    // ---------------- Reinstatement ----------------

    public PolicyLifecycleResult Reinstate(
        PolicyEntity policy,
        DateTime reinstatementDate,
        string reason)
    {
        var endorsement = _reinstatementWorkflow.StartReinstatement(policy, reinstatementDate, reason);
        _reinstatementWorkflow.ApproveReinstatement(policy, endorsement.Id);

        var snapshot = policy.CreateSnapshot();
        var version = _versionBuilder.CreateVersion(policy, endorsement, snapshot);

        policy.AddVersion(version);
        endorsement.MakeEffective();

        return new PolicyLifecycleResult(policy, version, endorsement, snapshot);
    }

    // ---------------- Reissue ----------------

    public PolicyLifecycleResult Reissue(
        PolicyEntity policy,
        DateTime effectiveDate,
        string reason,
        Action<PolicyEntity>? applyReissueChanges = null)
    {
        var endorsement = _reissueWorkflow.StartReissue(policy, effectiveDate, reason);
        _reissueWorkflow.ApproveReissue(policy, endorsement.Id);

        applyReissueChanges?.Invoke(policy);

        var snapshot = policy.CreateSnapshot();
        var version = _versionBuilder.CreateVersion(policy, endorsement, snapshot);

        policy.AddVersion(version);
        endorsement.MakeEffective();

        return new PolicyLifecycleResult(policy, version, endorsement, snapshot);
    }
}
