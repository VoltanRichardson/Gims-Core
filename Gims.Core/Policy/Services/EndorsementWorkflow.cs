using Gims.Core.Policy.Entities.Policy;
using Gims.Core.Policy.Enums;
using Gims.Core.Policy.Entities.PolicyEndorsement;
using PolicyEntity = Gims.Core.Policy.Entities.Policy.Policy;

namespace Gims.Core.Policy.Services;

public sealed class EndorsementWorkflow
{
    private readonly PolicyVersionBuilder _versionBuilder;

    public EndorsementWorkflow(PolicyVersionBuilder versionBuilder)
    {
        _versionBuilder = versionBuilder;
    }

    public Endorsement CreateDraft(
        PolicyEntity policy,
        EndorsementCategory category,
        EndorsementType type,
        DateTime effectiveDate,
        string reason)
    {
        return policy.CreateEndorsement(category, type, effectiveDate, reason);
    }

    public void Approve(PolicyEntity policy, Guid endorsementId)
    {
        policy.ApproveEndorsement(endorsementId);
    }

    public PolicyVersion Apply(PolicyEntity policy, Guid endorsementId)
    {
        var endorsement = policy.GetEndorsement(endorsementId);

        var snapshot = policy.CreateSnapshot();
        var version = _versionBuilder.CreateVersion(policy, endorsement, snapshot);

        policy.AddVersion(version);
        endorsement.MakeEffective();

        return version;
    }
}
