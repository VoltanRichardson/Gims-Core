using Gims.Core.Policy.Entities.Policy;
using Gims.Core.Policy.Entities.PolicyEndorsement;

using Gims.Core.Policy.Enums;
using PolicyEntity = Gims.Core.Policy.Entities.Policy.Policy;

namespace Gims.Core.Policy.Services;

public sealed class PolicyVersionBuilder
{
    public PolicyVersion CreateVersion(
        PolicyEntity policy,
        Endorsement endorsement,      // <- changed Endorsements -> Endorsement
       PolicySnapshot snapshot)
    {
        if (policy == null)
            throw new ArgumentNullException(nameof(policy));
        if (endorsement == null)
            throw new ArgumentNullException(nameof(endorsement));
        if (snapshot == null)
            throw new ArgumentNullException(nameof(snapshot));

        var previousVersion = policy.Versions
            .OrderByDescending(v => v.VersionNumber)
            .FirstOrDefault();

        var nextVersionNumber = previousVersion == null
            ? 1
            : previousVersion.VersionNumber + 1;

        var from = endorsement.RequestedEffectiveDate;
        var to = CalculateEffectiveTo(policy, endorsement, previousVersion);

        // Option B: risks come from the endorsement
        var risks = endorsement.Risks.ToList();

        return new PolicyVersion(
            nextVersionNumber,
            from,
            to,
            endorsement.Id,
            snapshot,
            risks
        );
    }

    private DateTime CalculateEffectiveTo(
        PolicyEntity policy,
        Endorsement endorsement,      // <- changed Endorsements -> Endorsement
        PolicyVersion? previousVersion)
    {
        var from = endorsement.RequestedEffectiveDate;

        switch (endorsement.Type)
        {
            case EndorsementType.NewBusiness:
            case EndorsementType.Renewal:
            case EndorsementType.Reissue:
            case EndorsementType.Reinstatement:
                return policy.TermType == PolicyTermType.FixedTerm
                    ? from.AddYears(1).AddDays(-1)
                    : DateTime.MaxValue;

            case EndorsementType.MidTermAdjustment:
                if (previousVersion == null)
                    throw new InvalidOperationException("Mid-term adjustment requires an existing version.");

                return previousVersion.EffectiveTo;

            case EndorsementType.Cancellation:
                if (previousVersion == null)
                    throw new InvalidOperationException("Cancellation requires an existing version.");

                return from;

            default:
                throw new InvalidOperationException("Unsupported endorsement type.");
        }
    }
}
