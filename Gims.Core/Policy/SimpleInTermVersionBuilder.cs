using Gims.Core.Policy.Entities.Policy;
using Gims.Core.Policy.Entities.PolicyEndorsement;
using Gims.Core.Policy.Entities.Risk;
using Gims.Core.Policy.Finance;
using Gims.Core.Reinsurance;

namespace Gims.Core.Policy;

public static class PolicyVersionBuilderv1
{
    public static PolicyVersion BuildInTermVersion(Policyold policy, Endorsement endorsement)
    {
        if (policy is null) throw new ArgumentNullException(nameof(policy));
        if (endorsement is null) throw new ArgumentNullException(nameof(endorsement));

        var nextVersionNumber =
            policy.Versions.Any()
                ? policy.Versions.Max(v => v.VersionNumber) + 1
                : 1;

        var from = DateOnly.FromDateTime(policy.PolicyPeriod.StartDate);
        var to = DateOnly.FromDateTime(policy.PolicyPeriod.EndDate);

        // ✅ TEMP snapshot (placeholder)
        var snapshot = new PolicySnapshot(
            risks: endorsement.Risks.ToList(),   // ✅ at least carries real input
            treaty: new TreatyVersion(
                Guid.NewGuid(),
                DateTime.UtcNow,
                DateTime.UtcNow.AddYears(1),
                "Default",
                "{}"
            ),
            allocation: new Allocation(0, 0, 0),
            financialState: FinancialState.Draft
        );

        return new PolicyVersion(
            nextVersionNumber,
            from,
            to,
            endorsement.Id,
            snapshot
        );
    }
}