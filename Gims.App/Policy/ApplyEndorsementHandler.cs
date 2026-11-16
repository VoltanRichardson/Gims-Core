using Gims.App.Policy;
using Gims.Core.Policy.Entities;
using Gims.Core.Policy.Entities.Policy;
using Gims.Core.Policy.Entities.PolicyEndorsement;
using Gims.Core.Policy.Entities.Risk;
using Gims.Core.Policy.Enums;
using Gims.Core.Policy.Finance;
using Gims.Core.Policy.Interfaces;

public class ApplyEndorsementHandler
{
    private readonly IPolicyRepository _repo;

    public ApplyEndorsementHandler(IPolicyRepository repo)
    {
        _repo = repo;
    }

    public async Task<Guid> Handle(ApplyEndorsementCommand cmd)
    {
        var policy = await _repo.GetByIdAsync(cmd.PolicyId)
                     ?? throw new InvalidOperationException("Policy not found.");

        var endorsement = policy.GetEndorsement(cmd.EndorsementId);

        var snapshot = BuildSnapshot(policy, endorsement);

        var version = policy.ApplyEndorsement(
            cmd.EndorsementId,
            snapshot
        );

        await _repo.UpdateAsync(policy);

        return version.Id;
    }

    private PolicySnapshot BuildSnapshot(Policy policy, Endorsement endorsement)
    {
        // Snapshot is FINANCIAL ONLY in Option‑B
        return new PolicySnapshot(
            treatyVersion: endorsement.SelectedTreatyVersionId,
            allocation: null, // allocation engine later
            financialState: FinancialState.Draft
        );
    }

}